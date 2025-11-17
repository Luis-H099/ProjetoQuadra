using Microsoft.AspNetCore.Mvc;
using ProjetoQuadra.Data.Repositorio.Interfaces;
using ProjetoQuadra.Models;
using System.Security.Claims;
using System.Threading.Tasks;
using System;
using System.Linq;

namespace ProjetoQuadra.Controllers
{
    public class ReservaController : Controller
    {
        private readonly IReservasRepositorio _reservasRepositorio;
        private readonly IUsuariosRepositorio _usuariosRepositorio;
        private readonly IQuadrasRepositorio _quadrasRepositorio;

        public ReservaController(
            IReservasRepositorio reservasRepositorio,
            IUsuariosRepositorio usuariosRepositorio,
            IQuadrasRepositorio quadrasRepositorio)
        {
            _reservasRepositorio = reservasRepositorio;
            _usuariosRepositorio = usuariosRepositorio;
            _quadrasRepositorio = quadrasRepositorio;
        }

        // GET: Página de aluguel/reserva
        [HttpGet]
        public async Task<IActionResult> Alugar(int quadraId = 5, string dataSelecionada = null)
        {
            var quadraSelecionada = await _quadrasRepositorio.GetQuadraPorId(quadraId);
            if (quadraSelecionada == null)
            {
                return NotFound("Quadra não encontrada.");
            }

            var viewModel = new ReservasViewModel
            {
                QuadraSelecionada = quadraSelecionada,
                DataConsulta = string.IsNullOrEmpty(dataSelecionada)
                    ? DateTime.Now
                    : DateTime.Parse(dataSelecionada),
                SlotsDisponiveis = new List<SlotDisponibilidade>() // Você pode calcular depois
            };

            return View(viewModel);
        }

        // POST: Reservar um slot
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReservarSlot(SlotDisponibilidade slotDados)
        {
            if (!TimeSpan.TryParse(slotDados.HorarioInicio, out TimeSpan horaInicio))
            {
                TempData["Error"] = "Horário inicial inválido.";
                return RedirectToAction(nameof(Alugar), new { quadraId = slotDados.QuadraId, dataSelecionada = slotDados.DataSelecionada });
            }

            if (!TimeSpan.TryParse(slotDados.HorarioFim, out TimeSpan horaFim))
            {
                TempData["Error"] = "Horário final inválido.";
                return RedirectToAction(nameof(Alugar), new { quadraId = slotDados.QuadraId, dataSelecionada = slotDados.DataSelecionada });
            }

            if (!DateTime.TryParse(slotDados.DataSelecionada, out DateTime dataReserva))
            {
                TempData["Error"] = "Data inválida.";
                return RedirectToAction(nameof(Alugar), new { quadraId = slotDados.QuadraId });
            }

            int usuarioId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            int quadraId = slotDados.QuadraId;

            var reservasExistentes = await _reservasRepositorio.GetReservasPorQuadraEData(quadraId, dataReserva.Date);

            bool sobreposicao = reservasExistentes.Any(r => r.hora_fim > horaInicio && r.hora_inicio < horaFim);

            if (sobreposicao)
            {
                TempData["Error"] = "Este horário não está mais disponível.";
                return RedirectToAction(nameof(Alugar), new { quadraId = quadraId, dataSelecionada = slotDados.DataSelecionada });
            }

            var novaReserva = new Reservas
            {
                id_usuario = usuarioId,
                id_quadra = quadraId,
                data_reserva = dataReserva,
                hora_inicio = horaInicio,
                hora_fim = horaFim,
                status = "Ativa",
                data_criacao = DateTime.Now,
                valor_total = 0
            };

            await _reservasRepositorio.AddReserva(novaReserva);

            TempData["Success"] = "Reserva realizada com sucesso!";
            return RedirectToAction(nameof(Index));
        }

        // Página inicial de reservas
        public IActionResult Index()
        {
            return View();
        }
    }
}
