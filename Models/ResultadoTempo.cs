using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Net;

namespace MauiAppTempoAgora.Models
{
    public class ResultadoTempo
    {
        public Tempo? Tempo { get; set; }
        public string? MensagemErro { get; set; }
        public HttpStatusCode? StatusCode { get; set; }
        public bool Sucesso => Tempo != null;
    }
}