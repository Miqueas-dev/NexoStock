using Microsoft.EntityFrameworkCore;
using NexoStock.Data;
using NexoStock.Models;

namespace NexoStock.Repository
{
    public class ChatRepository
    {
        private readonly AppDbContext _context;

        public ChatRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task GuardarMensajeAsync(
            MensajeChat mensaje)
        {
            _context.MensajesChat.Add(mensaje);

            await _context.SaveChangesAsync();
        }

        public async Task<List<MensajeChat>>
            ObtenerConversacionAsync(
                string usuario1,
                string usuario2)
        {
            return await _context.MensajesChat
                .AsNoTracking()
                .Where(mensaje =>
                    !mensaje.EsGlobal &&
                    (
                        (
                            mensaje.Remitente == usuario1 &&
                            mensaje.Destinatario == usuario2
                        )
                        ||
                        (
                            mensaje.Remitente == usuario2 &&
                            mensaje.Destinatario == usuario1
                        )
                    ))
                .OrderBy(mensaje => mensaje.FechaEnvio)
                .ToListAsync();
        }

        public async Task<List<MensajeChat>>
            ObtenerMensajesGeneralesAsync()
        {
            return await _context.MensajesChat
                .AsNoTracking()
                .Where(mensaje => mensaje.EsGlobal)
                .OrderBy(mensaje => mensaje.FechaEnvio)
                .ToListAsync();
        }

        public async Task<List<MensajeChat>>
            ObtenerHistorialCompletoAsync()
        {
            return await _context.MensajesChat
                .AsNoTracking()
                .OrderByDescending(
                    mensaje => mensaje.FechaEnvio)
                .ToListAsync();
        }
    }
}