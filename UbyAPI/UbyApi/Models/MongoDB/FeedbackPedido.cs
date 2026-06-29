using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;

namespace UbyApi.Models.MongoDB;

/// <summary>
/// Modelo de Feedback almacenado en MongoDB
/// Según la especificación: "Esta funcionalidad deberá ser almacenada en MongoDB"
/// El cliente podrá calificar la compra, el afiliado y el repartidor
/// </summary>
[BsonIgnoreExtraElements]
public class FeedbackPedido
{
    [BsonId]
    public ObjectId Id { get; set; }

    [BsonElement("num_pedido")]
    public int NumPedido { get; set; }

    [BsonElement("cedula_cliente")]
    public int CedulaCliente { get; set; }

    [BsonElement("cedula_comercio")]
    public string CedulaComercio { get; set; } = string.Empty;

    [BsonElement("id_repartidor")]
    public int IdRepartidor { get; set; }

    [BsonElement("comentario_compra")]
    public string? ComentarioCompra { get; set; }

    [BsonElement("comentario_afiliado")]
    public string? ComentarioAfiliado { get; set; }

    [BsonElement("comentario_repartidor")]
    public string? ComentarioRepartidor { get; set; }

    [BsonElement("calificacion_compra")]
    [BsonRepresentation(BsonType.Int32)]
    public int? CalificacionCompra { get; set; }  // 1-5 estrellas

    [BsonElement("calificacion_afiliado")]
    [BsonRepresentation(BsonType.Int32)]
    public int? CalificacionAfiliado { get; set; }  // 1-5 estrellas

    [BsonElement("calificacion_repartidor")]
    [BsonRepresentation(BsonType.Int32)]
    public int? CalificacionRepartidor { get; set; }  // 1-5 estrellas

    [BsonElement("fecha_creacion")]
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

    [BsonElement("fecha_actualizacion")]
    public DateTime FechaActualizacion { get; set; } = DateTime.UtcNow;

    [BsonElement("activo")]
    public bool Activo { get; set; } = true;
}
