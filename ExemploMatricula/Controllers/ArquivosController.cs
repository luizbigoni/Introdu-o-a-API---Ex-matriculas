using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ExemploMatricula.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ArquivosController : ControllerBase
    {
        private readonly string _caminhoUpload;
        public ArquivosController()
        {
            _caminhoUpload = Path.Combine(Directory.GetCurrentDirectory(), "uploads");

            if (!Directory.Exists(_caminhoUpload))
            {
                Directory.CreateDirectory(_caminhoUpload);
            }
        }


        [HttpPost("upload")]
        public IActionResult UploadArquivo(List<IFormFile> arquivos)
        {
            if (arquivos == null || arquivos.Count == 0)//verifica se tem algum arquivo

            {
                return BadRequest(new { Message = "Nenhum arquivo enviado." });
            }

            var arquivosSalvos = new List<string>();

            //pega um arquivo de cada vez ate a lista de arquivos acabar
            foreach (var arquivo in arquivos)
            {
                if (arquivo.Length > 5 * 1024 * 1024)//verifica se o arquivo é maior que 5MB
                {
                    return BadRequest($"O arquivo '{arquivo.FileName}' excede o tamanho máximo de 5MB.");
                }

                var extensao = Path.GetExtension(arquivo.FileName).ToLowerInvariant();
                var extensoesPermitidas = new[] { ".jpg", ".png", ".pdf" };
                if (string.IsNullOrEmpty(extensao) || !extensoesPermitidas.Contains(extensao))//verifica se o arquivo é dos tipos permitidos
                {
                    return BadRequest($"O tipo de arquivo '{arquivo.FileName}' não é permitido. Use .jpg, .png ou .pdf.");
                }

                var caminhoCompleto = Path.Combine(_caminhoUpload, arquivo.FileName);

                using (var stream = new FileStream(caminhoCompleto, FileMode.Create))
                {
                    // Alterado de CopyToAsync para CopyTo (versão síncrona)
                    arquivo.CopyTo(stream);
                }

                arquivosSalvos.Add(arquivo.FileName);
            }

            return Ok(new { Message = "Arquivos enviados com sucesso!", Arquivos = arquivosSalvos });
        }


        [HttpGet("Listar")]
        public IActionResult Listar()
        {
            var nomeDoArquivos = Directory.GetFiles(_caminhoUpload).Select(Path.GetFileName).ToList();
            return Ok(nomeDoArquivos);
        }


        [HttpGet("download/{nomeArquivo}")]
        public IActionResult Download(string nomeArquivo)
        {
            var caminhoCompleto = Path.Combine(_caminhoUpload, nomeArquivo);
            if (!System.IO.File.Exists(caminhoCompleto))
            {
                return NotFound(new { Message = "Arquivo não encontrado." });
            }

            var bytes = System.IO.File.ReadAllBytes(caminhoCompleto);
            string contentType = GetContentType(nomeArquivo);
            return File(bytes, contentType, nomeArquivo);
            /*
            var extensao = Path.GetExtension(nomeArquivo).ToLowerInvariant();
            var tipoConteudo = extensao switch
            {
                ".jpg" => "image/jpeg",
                ".png" => "image/png",
                ".pdf" => "application/pdf",
                _ => "application/octet-stream"
            };
            var bytes = System.IO.File.ReadAllBytes(caminhoCompleto);
            return File(bytes, tipoConteudo, nomeArquivo);
            */
        }

        [HttpDelete("deletar/{nomeArquivo}")]
        public IActionResult Deletar(string nomeArquivo)
        {
            var caminhoCompleto = Path.Combine(_caminhoUpload, nomeArquivo);
            if (!System.IO.File.Exists(caminhoCompleto))
            {
                return NotFound(new { Message = "Arquivo não encontrado." });
            }
            System.IO.File.Delete(caminhoCompleto);
            return Ok(new { Message = "Arquivo deletado com sucesso." });
        }

        private string GetContentType(string nomeArquivo)
        {
            var extensao = Path.GetExtension(nomeArquivo).ToLowerInvariant();
            return extensao switch
            {
                ".jpg" => "image/jpeg",
                ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".pdf" => "application/pdf",
                _ => "application/octet-stream",
            };
        }
    }
}
