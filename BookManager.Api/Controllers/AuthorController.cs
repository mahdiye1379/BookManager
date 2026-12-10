using BookManager.Application.Interface;
using Microsoft.AspNetCore.Mvc;
using BookManager.Domain.Model.Books;
using BookManager.Contracts;

namespace BookManager.Api.Controllers
{
    [Route("api/[controller]/[Action]")]
    [ApiController]
    public class AuthorController : ControllerBase
    {
        IAuthorApiClient _authorRepository;
        public AuthorController(IAuthorApiClient authorRepository)
        {
            _authorRepository = authorRepository;
        }

        [HttpPost]
        public async Task<IActionResult> Save([FromBody] AuthorDTO authorDto)
        {
            Author author =ToAuthor(authorDto);
             (bool state, string message) = await _authorRepository.SaveAuthor(author);
            if (state is true)
            {
                return Ok(message);
            }
            else
            {
                return BadRequest(message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            List<Author>? authorsList = await _authorRepository.GetAuthors();
            List<AuthorDTO>? authorDTOs = ToAuthorDTOList(authorsList);
            return Ok(authorDTOs);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetOne([FromRoute] Guid Id)
        {
            Author? OneAuthor = await _authorRepository.GetOne(Id);
            if (OneAuthor is null)
                return NotFound();
            AuthorDTO? authorDTO = ToAuthorDTO(OneAuthor);

            return Ok(authorDTO);

        }

        public Author ToAuthor(AuthorDTO authorDTO)
        {
            Author x = new Author()
            {
                ID = authorDTO.ID,
                Bio = authorDTO.Bio,
                Image = authorDTO.Image,
                Name = authorDTO.Name,
                Country = authorDTO.Country,
            };
            return x;
        }
        public AuthorDTO? ToAuthorDTO(Author author)
        {
            AuthorDTO dto = new AuthorDTO
            {
                ID = author.ID,
                Bio = author.Bio,
                Country = author.Country,
                Image = author.Image,
                Name = author.Name,
            };
            return dto;
        }
        public List<AuthorDTO>? ToAuthorDTOList(List<Author> authors)
        {
            List<AuthorDTO>? list = new List<AuthorDTO>();
            foreach (Author author in authors)
            {
                AuthorDTO dto = new AuthorDTO
                {
                    ID = author.ID,
                    Bio = author.Bio,
                    Country = author.Country,
                    Image = author.Image,
                    Name = author.Name,
                };
                list.Add(dto);
            }
            return list;
        }
    }
}
