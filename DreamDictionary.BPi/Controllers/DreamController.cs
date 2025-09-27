using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text.Json.Serialization;
using static DreamDictionary.BPi.Controllers.DreamController;

namespace DreamDictionary.BPi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DreamController : ControllerBase
    {
        private static readonly Response? result;

      
        [HttpGet("Number_list")]
        public IActionResult GetData()
        {
           

            string fileName = "DreamDictionary.json";
            string json = System.IO.File.ReadAllText(fileName);

            var lst = JsonConvert.DeserializeObject<Response>(json);

            return Ok(lst.BlogHeader);
        }

        [HttpGet("Number_list/{BlogId}")]
        public IActionResult GetAnswer(int BlogId)
        {
            string fileName = "DreamDictionary.json";
            string json = System.IO.File.ReadAllText(fileName);

            var result = JsonConvert.DeserializeObject<Response>(json);

            var item = result.BlogDetail.Where(x => x.BlogId == BlogId ).ToList();

            return Ok(item);

        }



        public class Response
        {
            public Blogheader[] BlogHeader { get; set; }
            public Blogdetail[] BlogDetail { get; set; }
        }

        public class Blogheader
        {
            public int BlogId { get; set; }
            public string BlogTitle { get; set; }
        }

        public class Blogdetail
        {
            public int BlogDetailId { get; set; }
            public int BlogId { get; set; }
            public string BlogContent { get; set; }
        }

    }




}
