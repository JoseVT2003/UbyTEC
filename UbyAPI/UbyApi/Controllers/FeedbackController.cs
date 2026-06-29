using Microsoft.AspNetCore.Mvc;
using UbyApi.Models.MongoDB;
using UbyApi.Services;

namespace UbyApi.Controllers;

/// <summary>
/// Controlador para gestionar Feedback de pedidos en MongoDB
/// Proporciona endpoints para crear, obtener, actualizar y eliminar comentarios
/// de clientes sobre pedidos, comercios y repartidores
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Tags("Feedback y Reseñas")]
public class FeedbackController : ControllerBase
{
    private readonly FeedbackService _feedbackService;
    private readonly ILogger<FeedbackController> _logger;

    public FeedbackController(FeedbackService feedbackService, ILogger<FeedbackController> logger)
    {
        _feedbackService = feedbackService;
        _logger = logger;
    }

    /// <summary>
    /// Obtiene el feedback de un pedido específico
    /// </summary>
    /// <param name="numPedido">Número del pedido</param>
    /// <returns>Feedback del pedido si existe</returns>
    [HttpGet("{numPedido}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<FeedbackPedido>> ObtenerFeedback(int numPedido)
    {
        try
        {
            var feedback = await _feedbackService.ObtenerFeedbackPorPedidoAsync(numPedido);
            if (feedback == null)
                return NotFound(new { mensaje = "Feedback no encontrado para este pedido" });

            return Ok(feedback);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error al obtener feedback: {ex.Message}");
            return StatusCode(500, new { error = ex.Message });
        }
    }

    /// <summary>
    /// Obtiene todos los feedbacks de un cliente
    /// </summary>
    /// <param name="cedulaCliente">Cédula del cliente</param>
    /// <returns>Lista de feedbacks del cliente</returns>
    [HttpGet("cliente/{cedulaCliente}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<FeedbackPedido>>> ObtenerFeedbacksCliente(int cedulaCliente)
    {
        try
        {
            var feedbacks = await _feedbackService.ObtenerFeedbacksPorClienteAsync(cedulaCliente);
            return Ok(feedbacks);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error al obtener feedbacks del cliente: {ex.Message}");
            return StatusCode(500, new { error = ex.Message });
        }
    }

    /// <summary>
    /// Obtiene todos los feedbacks de un comercio afiliado
    /// </summary>
    /// <param name="cedulaComercio">Cédula jurídica del comercio</param>
    /// <returns>Lista de feedbacks del comercio</returns>
    [HttpGet("comercio/{cedulaComercio}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<FeedbackPedido>>> ObtenerFeedbacksComercio(string cedulaComercio)
    {
        try
        {
            var feedbacks = await _feedbackService.ObtenerFeedbacksPorComercioAsync(cedulaComercio);
            return Ok(feedbacks);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error al obtener feedbacks del comercio: {ex.Message}");
            return StatusCode(500, new { error = ex.Message });
        }
    }

    /// <summary>
    /// Obtiene todos los feedbacks de un repartidor
    /// </summary>
    /// <param name="idRepartidor">ID del repartidor</param>
    /// <returns>Lista de feedbacks del repartidor</returns>
    [HttpGet("repartidor/{idRepartidor}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<FeedbackPedido>>> ObtenerFeedbacksRepartidor(int idRepartidor)
    {
        try
        {
            var feedbacks = await _feedbackService.ObtenerFeedbacksPorRepartidorAsync(idRepartidor);
            return Ok(feedbacks);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error al obtener feedbacks del repartidor: {ex.Message}");
            return StatusCode(500, new { error = ex.Message });
        }
    }

    /// <summary>
    /// Crea un nuevo feedback para un pedido
    /// El cliente puede calificar y comentar sobre la compra, el comercio y el repartidor
    /// </summary>
    /// <param name="feedback">Datos del feedback a crear</param>
    /// <returns>Feedback creado</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<FeedbackPedido>> CrearFeedback([FromBody] FeedbackPedido feedback)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Validacion: las calificaciones deben estar entre 1 y 5
            if ((feedback.CalificacionCompra.HasValue && (feedback.CalificacionCompra < 1 || feedback.CalificacionCompra > 5)) ||
                (feedback.CalificacionAfiliado.HasValue && (feedback.CalificacionAfiliado < 1 || feedback.CalificacionAfiliado > 5)) ||
                (feedback.CalificacionRepartidor.HasValue && (feedback.CalificacionRepartidor < 1 || feedback.CalificacionRepartidor > 5)))
            {
                return BadRequest(new { error = "Las calificaciones deben estar entre 1 y 5" });
            }

            var feedbackCreado = await _feedbackService.CrearFeedbackAsync(feedback);
            return CreatedAtAction(nameof(ObtenerFeedback), new { numPedido = feedbackCreado.NumPedido }, feedbackCreado);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error al crear feedback: {ex.Message}");
            return StatusCode(500, new { error = ex.Message });
        }
    }

    /// <summary>
    /// Actualiza un feedback existente
    /// </summary>
    /// <param name="numPedido">Número del pedido</param>
    /// <param name="feedback">Datos actualizados del feedback</param>
    /// <returns>Feedback actualizado</returns>
    [HttpPut("{numPedido}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<FeedbackPedido>> ActualizarFeedback(int numPedido, [FromBody] FeedbackPedido feedback)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var feedbackActualizado = await _feedbackService.ActualizarFeedbackAsync(numPedido, feedback);
            if (feedbackActualizado == null)
                return NotFound(new { mensaje = "Feedback no encontrado" });

            return Ok(feedbackActualizado);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error al actualizar feedback: {ex.Message}");
            return StatusCode(500, new { error = ex.Message });
        }
    }

    /// <summary>
    /// Elimina un feedback
    /// </summary>
    /// <param name="numPedido">Número del pedido</param>
    /// <returns>Resultado de la operación</returns>
    [HttpDelete("{numPedido}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> EliminarFeedback(int numPedido)
    {
        try
        {
            var resultado = await _feedbackService.EliminarFeedbackAsync(numPedido);
            if (!resultado)
                return NotFound(new { mensaje = "Feedback no encontrado" });

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error al eliminar feedback: {ex.Message}");
            return StatusCode(500, new { error = ex.Message });
        }
    }

    /// <summary>
    /// Obtiene estadísticas de calificación de un comercio
    /// </summary>
    /// <param name="cedulaComercio">Cédula jurídica del comercio</param>
    /// <returns>Estadísticas de ratings</returns>
    [HttpGet("estadisticas/comercio/{cedulaComercio}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<dynamic>> ObtenerEstadisticasComercio(string cedulaComercio)
    {
        try
        {
            var estadisticas = await _feedbackService.ObtenerEstadisticasComercioAsync(cedulaComercio);
            return Ok(estadisticas);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error al obtener estadísticas: {ex.Message}");
            return StatusCode(500, new { error = ex.Message });
        }
    }

    /// <summary>
    /// Obtiene estadísticas de calificación de un repartidor
    /// </summary>
    /// <param name="idRepartidor">ID del repartidor</param>
    /// <returns>Estadísticas de ratings</returns>
    [HttpGet("estadisticas/repartidor/{idRepartidor}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<dynamic>> ObtenerEstadisticasRepartidor(int idRepartidor)
    {
        try
        {
            var estadisticas = await _feedbackService.ObtenerEstadisticasRepartidorAsync(idRepartidor);
            return Ok(estadisticas);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error al obtener estadísticas: {ex.Message}");
            return StatusCode(500, new { error = ex.Message });
        }
    }
}
