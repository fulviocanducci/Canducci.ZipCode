using System.Text.Json.Serialization;

namespace Canducci.Zip.Models
{
    /// <summary>Represents an address and location data returned by a ZIP code lookup.</summary>
    public class ZipCodeItem
    {
        /// <summary>Gets or sets the ZIP code.</summary>
        [JsonPropertyName("cep")]
        public string Zip { get; set; }

        /// <summary>Gets or sets the street address.</summary>
        [JsonPropertyName("logradouro")]
        public string Address { get; set; }

        /// <summary>Gets or sets the address complement.</summary>
        [JsonPropertyName("complemento")]
        public string Complement { get; set; }

        /// <summary>Gets or sets the district or neighborhood.</summary>
        [JsonPropertyName("bairro")]
        public string District { get; set; }

        /// <summary>Gets or sets the city name.</summary>
        [JsonPropertyName("localidade")]
        public string City { get; set; }

        /// <summary>Gets or sets the state abbreviation.</summary>
        [JsonPropertyName("uf")]
        public string Uf { get; set; }

        /// <summary>Gets or sets the IBGE city code.</summary>
        [JsonPropertyName("ibge")]
        public string Ibge { get; set; }

        /// <summary>Gets or sets the GIA code.</summary>
        [JsonPropertyName("gia")]
        public string Gia { get; set; }

        /// <summary>Gets or sets the area code.</summary>
        [JsonPropertyName("ddd")]
        public string Ddd { get; set; }

        /// <summary>Gets or sets the SIAFI code.</summary>
        [JsonPropertyName("siafi")]
        public string Siafi { get; set; }

        /// <summary>Gets or sets the unit value.</summary>
        [JsonPropertyName("unidade")]
        public string Unity { get; set; }

        /// <summary>Gets or sets the full state name.</summary>
        [JsonPropertyName("estado")]
        public string State { get; set; }

        /// <summary>Gets or sets the region name.</summary>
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