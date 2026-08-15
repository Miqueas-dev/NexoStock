using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexoStock.Repository;

namespace NexoStock.Controllers
{
    [Authorize]
    public class ChatController : Controller
    {
        private readonly ChatRepository _chatRepository;

        public ChatController(
            ChatRepository chatRepository)
        {
            _chatRepository = chatRepository;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [Authorize(Roles = "Administrador")]
        [HttpGet]
        public async Task<IActionResult> Historial()
        {
            var mensajes =
                await _chatRepository
                    .ObtenerHistorialCompletoAsync();

            return View(mensajes);
        }
    }
}