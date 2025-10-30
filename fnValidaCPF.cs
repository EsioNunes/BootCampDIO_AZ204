using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Text.RegularExpressions;

namespace ServicoCPF
{
    public static class fnValidaCPF
    {
        [FunctionName("fnValidaCPF")]
        public static async Task<IActionResult> Run([HttpTrigger(AuthorizationLevel.Function, "post", Route = null)] HttpRequest req, ILogger log)
        {
            string requestBody = await new StreamReader(req.Body).ReadToEndAsync();
            dynamic dados = JsonConvert.DeserializeObject(requestBody);
            if (dados == null || dados!.cpf == null)
            {
                return new BadRequestObjectResult("CPF não informado");
            }
            
            string cpfValidar = dados.cpf;
            
            if (ValidarCPF(cpfValidar))
            {
                return new OkObjectResult("CPF Válido");
            }
            else
            {
                return new BadRequestObjectResult("CPF não Válido");
            }
        }

        public static bool ValidarCPF(string cpf)
        {
            // Remove caracteres não numéricos
            cpf = Regex.Replace(cpf, "[^0-9]", "");

            // Verifica se tem 11 dígitos
            if (cpf.Length != 11)
                return false;

            // Verifica se todos os dígitos são iguais
            if (new string(cpf[0], cpf.Length) == cpf)
                return false;

            // Calcula o primeiro dígito verificador
            int soma = 0;
            for (int i = 0; i < 9; i++)
                soma += (cpf[i] - '0') * (10 - i);

            int primeiroDigito = soma % 11;
            primeiroDigito = primeiroDigito < 2 ? 0 : 11 - primeiroDigito;

            // Verifica o primeiro dígito
            if ((cpf[9] - '0') != primeiroDigito)
                return false;

            // Calcula o segundo dígito verificador
            soma = 0;
            for (int i = 0; i < 10; i++)
                soma += (cpf[i] - '0') * (11 - i);

            int segundoDigito = soma % 11;
            segundoDigito = segundoDigito < 2 ? 0 : 11 - segundoDigito;

            // Verifica o segundo dígito
            return (cpf[10] - '0') == segundoDigito;
        }
    }
}
