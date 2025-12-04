using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;

namespace DBI0_2_Web.Models
{
    public class Ausleihe
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }
        
        public required string BenutzerId { get; set; }
        public required string BuchId { get; set; }
        public DateTime AusleihDatum { get; set; }
        public DateTime? RueckgabeDatum { get; set; }
        public bool IstZurueckgegeben { get; set; }
    }
}