using System.Text.Json.Serialization;

namespace Canducci.Zip.Models
{
    public class ZipCodeItem
    {
        [JsonPropertyName("cep")]
        public string Zip { get; set; }

        [JsonPropertyName("logradouro")]
        public string Address { get; set; }

        [JsonPropertyName("complemento")]
        public string Complement { get; set; }

        [JsonPropertyName("bairro")]
        public string District { get; set; }

        [JsonPropertyName("localidade")]
        public string City { get; set; }

        [JsonPropertyName("uf")]
        public string Uf { get; set; }

        [JsonPropertyName("ibge")]
        public string Ibge { get; set; }

        [JsonPropertyName("gia")]
        public string Gia { get; set; }

        [JsonPropertyName("ddd")]
        public string Ddd { get; set; }

        [JsonPropertyName("siafi")]
        public string Siafi { get; set; }

        [JsonPropertyName("unidade")]
        public string Unity { get; set; }

        [JsonPropertyName("estado")]
        public string State { get; set; }

        [JsonPropertyName("regiao")]
        public string Region { get; set; }
    }
}

//{
//    "cep": "01001-000",
//  "logradouro": "Praça da Sé",
//  "complemento": "lado ímpar",
//  "unidade": "",
//  "bairro": "Sé",
//  "localidade": "São Paulo",
//  "uf": "SP",
//  "estado": "São Paulo",
//  "regiao": "Sudeste",
//  "ibge": "3550308",
//  "gia": "1004",
//  "ddd": "11",
//  "siafi": "7107"
//}