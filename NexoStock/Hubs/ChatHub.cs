using Microsoft.AspNetCore.SignalR;
using NexoStock.Models;
using NexoStock.Repository;
using System.Collections.Concurrent;

namespace NexoStock.Hubs
{
    public class ChatHub : Hub
    {
        private readonly ChatRepository _chatRepository;

        private static readonly
            ConcurrentDictionary<string, UsuarioConectado>
            _usuarios = new();

        public ChatHub(
            ChatRepository chatRepository)
        {
            _chatRepository = chatRepository;
        }

        public override async Task OnConnectedAsync()
        {
            var nombre =
                Context.User?.Identity?.Name;

            if (string.IsNullOrWhiteSpace(nombre))
            {
                await base.OnConnectedAsync();
                return;
            }

            var rol = ObtenerRolActual();

            _usuarios[Context.ConnectionId] =
                new UsuarioConectado
                {
                    Nombre = nombre,
                    Rol = rol
                };

            // Los administradores pertenecen a un grupo especial.
            if (rol == "Administrador")
            {
                await Groups.AddToGroupAsync(
                    Context.ConnectionId,
                    "Administradores");
            }

            await ActualizarUsuarios();

            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(
            Exception? exception)
        {
            _usuarios.TryRemove(
                Context.ConnectionId,
                out _);

            await ActualizarUsuarios();

            await base.OnDisconnectedAsync(exception);
        }

        // SOLO ADMINISTRADOR
        public async Task EnviarMensajeGeneral(
            string mensaje)
        {
            if (!Context.User!.IsInRole("Administrador"))
            {
                throw new HubException(
                    "Solo el administrador puede enviar comunicados generales.");
            }

            mensaje = mensaje?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(mensaje))
            {
                return;
            }

            var usuario =
                Context.User.Identity?.Name
                ?? "Administrador";

            var fecha = DateTime.Now;

            var mensajeChat = new MensajeChat
            {
                Remitente = usuario,
                Destinatario = null,
                RolRemitente = "Administrador",
                Contenido = mensaje,
                FechaEnvio = fecha,
                EsGlobal = true
            };

            await _chatRepository
                .GuardarMensajeAsync(mensajeChat);

            await Clients.All.SendAsync(
                "RecibirMensajeGeneral",
                usuario,
                mensaje,
                fecha.ToString("o"));
        }

        // MENSAJE PRIVADO
        public async Task EnviarMensajePrivado(
            string connectionId,
            string mensaje)
        {
            mensaje = mensaje?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(mensaje))
            {
                return;
            }

            if (!_usuarios.TryGetValue(
                connectionId,
                out var destinatario))
            {
                throw new HubException(
                    "El usuario ya no se encuentra conectado.");
            }

            if (connectionId == Context.ConnectionId)
            {
                return;
            }

            var remitente =
                Context.User?.Identity?.Name
                ?? "Usuario";

            var rolRemitente =
                ObtenerRolActual();

            var fecha =
                DateTime.Now;

            var mensajeChat =
                new MensajeChat
                {
                    Remitente = remitente,

                    Destinatario =
                        destinatario.Nombre,

                    RolRemitente =
                        rolRemitente,

                    Contenido =
                        mensaje,

                    FechaEnvio =
                        fecha,

                    EsGlobal =
                        false
                };

            await _chatRepository
                .GuardarMensajeAsync(mensajeChat);

            // Destinatario
            await Clients
                .Client(connectionId)
                .SendAsync(
                    "RecibirMensajePrivado",
                    remitente,
                    destinatario.Nombre,
                    mensaje,
                    fecha.ToString("o"));

            // Remitente
            await Clients
                .Caller
                .SendAsync(
                    "RecibirMensajePrivado",
                    remitente,
                    destinatario.Nombre,
                    mensaje,
                    fecha.ToString("o"));

            /*
             * Si la conversación NO incluye al administrador,
             * los administradores reciben una copia de supervisión.
             */
            if (
                rolRemitente != "Administrador" &&
                destinatario.Rol != "Administrador")
            {
                await Clients
                    .Group("Administradores")
                    .SendAsync(
                        "RecibirMensajeSupervision",
                        remitente,
                        destinatario.Nombre,
                        mensaje,
                        fecha.ToString("o"));
            }
        }

        // CARGAR CONVERSACIÓN PRIVADA
        public async Task CargarConversacion(
            string otroUsuario)
        {
            var usuarioActual =
                Context.User?.Identity?.Name;

            if (string.IsNullOrWhiteSpace(usuarioActual))
            {
                return;
            }

            var mensajes =
                await _chatRepository
                    .ObtenerConversacionAsync(
                        usuarioActual,
                        otroUsuario);

            await Clients.Caller.SendAsync(
                "CargarConversacion",
                mensajes.Select(mensaje => new
                {
                    remitente = mensaje.Remitente,
                    destinatario = mensaje.Destinatario,
                    contenido = mensaje.Contenido,
                    fechaEnvio =
                        mensaje.FechaEnvio.ToString("o")
                }));
        }

        // CARGAR COMUNICADOS GENERALES
        public async Task CargarMensajesGenerales()
        {
            var mensajes =
                await _chatRepository
                    .ObtenerMensajesGeneralesAsync();

            await Clients.Caller.SendAsync(
                "CargarMensajesGenerales",
                mensajes.Select(mensaje => new
                {
                    remitente = mensaje.Remitente,
                    contenido = mensaje.Contenido,
                    fechaEnvio =
                        mensaje.FechaEnvio.ToString("o")
                }));
        }

        private async Task ActualizarUsuarios()
        {
            var usuarios =
                _usuarios
                    .Select(usuario => new
                    {
                        connectionId =
                            usuario.Key,

                        nombre =
                            usuario.Value.Nombre,

                        rol =
                            usuario.Value.Rol
                    })
                    .ToList();

            await Clients.All.SendAsync(
                "UsuariosConectados",
                usuarios);
        }

        private string ObtenerRolActual()
        {
            if (Context.User?.IsInRole(
                    "Administrador") == true)
            {
                return "Administrador";
            }

            if (Context.User?.IsInRole(
                    "Vendedor") == true)
            {
                return "Vendedor";
            }

            if (Context.User?.IsInRole(
                    "Almacen") == true)
            {
                return "Almacen";
            }

            return "Sin rol";
        }

        private class UsuarioConectado
        {
            public string Nombre { get; set; }
                = string.Empty;

            public string Rol { get; set; }
                = string.Empty;
        }
    }
}