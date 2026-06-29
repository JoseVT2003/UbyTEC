using MongoDB.Driver;
using MongoDB.Bson;
using UbyApi.Models.MongoDB;

namespace UbyApi.Services;

/// <summary>
/// Servicio para gestionar Feedback de pedidos en MongoDB
/// Proporciona operaciones CRUD para comentarios y calificaciones
/// almacenados en MongoDB según la especificación del proyecto
/// </summary>
public class FeedbackService
{
    private readonly IMongoCollection<FeedbackPedido> _feedbackCollection;
    private readonly ILogger<FeedbackService> _logger;

    public FeedbackService(IConfiguration configuration, ILogger<FeedbackService> logger)
    {
        _logger = logger;

        try
        {
            var mongoClient = new MongoClient(configuration.GetConnectionString("MongoDB"));
            var mongoDatabase = mongoClient.GetDatabase("UbyTec");
            _feedbackCollection = mongoDatabase.GetCollection<FeedbackPedido>("Feedback");

            // Crear índices para optimizar búsquedas
            var indexKeys = Builders<FeedbackPedido>.IndexKeys
                .Ascending(f => f.NumPedido)
                .Ascending(f => f.CedulaCliente)
                .Ascending(f => f.CedulaComercio);
            
            try
            {
                _feedbackCollection.Indexes.CreateOne(
                    new CreateIndexModel<FeedbackPedido>(indexKeys, new CreateIndexOptions { Unique = false })
                );
            }
            catch (MongoCommandException)
            {
                // El índice puede que ya exista
                _logger.LogWarning("Índice de Feedback ya existe en MongoDB");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error al conectar a MongoDB: {ex.Message}");
            throw;
        }
    }

    /// <summary>
    /// Obtiene el feedback de un pedido específico
    /// </summary>
    public async Task<FeedbackPedido?> ObtenerFeedbackPorPedidoAsync(int numPedido)
    {
        _logger.LogInformation($"Obteniendo feedback para pedido: {numPedido}");
        
        var filter = Builders<FeedbackPedido>.Filter.Eq(f => f.NumPedido, numPedido);
        return await _feedbackCollection.Find(filter).FirstOrDefaultAsync();
    }

    /// <summary>
    /// Obtiene todos los feedbacks de un cliente
    /// </summary>
    public async Task<List<FeedbackPedido>> ObtenerFeedbacksPorClienteAsync(int cedulaCliente)
    {
        _logger.LogInformation($"Obteniendo feedbacks para cliente: {cedulaCliente}");
        
        var filter = Builders<FeedbackPedido>.Filter.Eq(f => f.CedulaCliente, cedulaCliente);
        return await _feedbackCollection.Find(filter)
            .SortByDescending(f => f.FechaCreacion)
            .ToListAsync();
    }

    /// <summary>
    /// Obtiene todos los feedbacks de un comercio afiliado
    /// </summary>
    public async Task<List<FeedbackPedido>> ObtenerFeedbacksPorComercioAsync(string cedulaComercio)
    {
        _logger.LogInformation($"Obteniendo feedbacks para comercio: {cedulaComercio}");
        
        var filter = Builders<FeedbackPedido>.Filter.Eq(f => f.CedulaComercio, cedulaComercio);
        return await _feedbackCollection.Find(filter)
            .SortByDescending(f => f.FechaCreacion)
            .ToListAsync();
    }

    /// <summary>
    /// Obtiene todos los feedbacks de un repartidor
    /// </summary>
    public async Task<List<FeedbackPedido>> ObtenerFeedbacksPorRepartidorAsync(int idRepartidor)
    {
        _logger.LogInformation($"Obteniendo feedbacks para repartidor: {idRepartidor}");
        
        var filter = Builders<FeedbackPedido>.Filter.Eq(f => f.IdRepartidor, idRepartidor);
        return await _feedbackCollection.Find(filter)
            .SortByDescending(f => f.FechaCreacion)
            .ToListAsync();
    }

    /// <summary>
    /// Crea un nuevo feedback para un pedido
    /// </summary>
    public async Task<FeedbackPedido> CrearFeedbackAsync(FeedbackPedido feedback)
    {
        _logger.LogInformation($"Creando feedback para pedido: {feedback.NumPedido}");
        
        try
        {
            feedback.FechaCreacion = DateTime.UtcNow;
            feedback.FechaActualizacion = DateTime.UtcNow;
            
            await _feedbackCollection.InsertOneAsync(feedback);
            return feedback;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error al crear feedback: {ex.Message}");
            throw;
        }
    }

    /// <summary>
    /// Actualiza un feedback existente
    /// </summary>
    public async Task<FeedbackPedido?> ActualizarFeedbackAsync(int numPedido, FeedbackPedido feedbackActualizado)
    {
        _logger.LogInformation($"Actualizando feedback para pedido: {numPedido}");
        
        try
        {
            feedbackActualizado.FechaActualizacion = DateTime.UtcNow;
            var filter = Builders<FeedbackPedido>.Filter.Eq(f => f.NumPedido, numPedido);
            
            var options = new FindOneAndUpdateOptions<FeedbackPedido>
            {
                ReturnDocument = ReturnDocument.After
            };

            var update = Builders<FeedbackPedido>.Update
                .Set(f => f.ComentarioCompra, feedbackActualizado.ComentarioCompra)
                .Set(f => f.ComentarioAfiliado, feedbackActualizado.ComentarioAfiliado)
                .Set(f => f.ComentarioRepartidor, feedbackActualizado.ComentarioRepartidor)
                .Set(f => f.CalificacionCompra, feedbackActualizado.CalificacionCompra)
                .Set(f => f.CalificacionAfiliado, feedbackActualizado.CalificacionAfiliado)
                .Set(f => f.CalificacionRepartidor, feedbackActualizado.CalificacionRepartidor)
                .Set(f => f.FechaActualizacion, DateTime.UtcNow);

            return await _feedbackCollection.FindOneAndUpdateAsync(filter, update, options);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error al actualizar feedback: {ex.Message}");
            throw;
        }
    }

    /// <summary>
    /// Elimina (marca como inactivo) un feedback
    /// </summary>
    public async Task<bool> EliminarFeedbackAsync(int numPedido)
    {
        _logger.LogInformation($"Eliminando feedback para pedido: {numPedido}");
        
        try
        {
            var filter = Builders<FeedbackPedido>.Filter.Eq(f => f.NumPedido, numPedido);
            var update = Builders<FeedbackPedido>.Update
                .Set(f => f.Activo, false)
                .Set(f => f.FechaActualizacion, DateTime.UtcNow);

            var result = await _feedbackCollection.UpdateOneAsync(filter, update);
            return result.ModifiedCount > 0;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error al eliminar feedback: {ex.Message}");
            throw;
        }
    }

    /// <summary>
    /// Obtiene estadísticas de rating de un comercio
    /// </summary>
    public async Task<dynamic> ObtenerEstadisticasComercioAsync(string cedulaComercio)
    {
        _logger.LogInformation($"Obteniendo estadísticas para comercio: {cedulaComercio}");
        
        try
        {
            var filter = Builders<FeedbackPedido>.Filter.Eq(f => f.CedulaComercio, cedulaComercio);
            var allFeedbacks = await _feedbackCollection.Find(filter).ToListAsync();

            if (allFeedbacks.Count == 0)
                return new { promedio_calificacion = 0, total_resenas = 0 };

            var calificaciones = allFeedbacks.Where(f => f.CalificacionAfiliado.HasValue).Select(f => f.CalificacionAfiliado.Value).ToList();

            return new
            {
                promedio_calificacion = calificaciones.Count > 0 ? calificaciones.Average() : 0,
                total_resenas = allFeedbacks.Count,
                min_calificacion = calificaciones.Count > 0 ? calificaciones.Min() : 0,
                max_calificacion = calificaciones.Count > 0 ? calificaciones.Max() : 0
            };
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error al obtener estadísticas: {ex.Message}");
            throw;
        }
    }

    /// <summary>
    /// Obtiene estadísticas de rating de un repartidor
    /// </summary>
    public async Task<dynamic> ObtenerEstadisticasRepartidorAsync(int idRepartidor)
    {
        _logger.LogInformation($"Obteniendo estadísticas para repartidor: {idRepartidor}");
        
        try
        {
            var filter = Builders<FeedbackPedido>.Filter.Eq(f => f.IdRepartidor, idRepartidor);
            var allFeedbacks = await _feedbackCollection.Find(filter).ToListAsync();

            if (allFeedbacks.Count == 0)
                return new { promedio_calificacion = 0, total_resenas = 0 };

            var calificaciones = allFeedbacks.Where(f => f.CalificacionRepartidor.HasValue).Select(f => f.CalificacionRepartidor.Value).ToList();

            return new
            {
                promedio_calificacion = calificaciones.Count > 0 ? calificaciones.Average() : 0,
                total_resenas = allFeedbacks.Count,
                min_calificacion = calificaciones.Count > 0 ? calificaciones.Min() : 0,
                max_calificacion = calificaciones.Count > 0 ? calificaciones.Max() : 0
            };
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error al obtener estadísticas: {ex.Message}");
            throw;
        }
    }
}
