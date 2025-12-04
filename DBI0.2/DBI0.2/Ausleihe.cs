using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;

namespace DBI0_2;

public class Ausleihe
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = string.Empty;
    
    public string BenutzerId { get; set; } = string.Empty;
    public string BuchId { get; set; } = string.Empty;
    public DateTime AusleihDatum { get; set; }
    public DateTime? RueckgabeDatum { get; set; }
    public bool IstZurueckgegeben { get; set; }
}