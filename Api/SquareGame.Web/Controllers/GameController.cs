using SquareGame.Web.Models;
using SquareGame.Web.Services;
using Microsoft.AspNetCore.Mvc;
using System;

namespace SquareGame.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GameController : ControllerBase
    {
        private readonly SquareGameEngine gameEngine;

        public GameController()
        {
            gameEngine = new SquareGameEngine();
        }

        [HttpPost("{rules}/nextMove")]
        public IActionResult GetNextMove(string rules, [FromBody] BoardDto boardDto)
        {
            try
            {
                if (rules != "squares")
                {
                    return BadRequest(new
                    {
                        error = "Unsupported game rules",
                        message = $"Rules '{rules}' are not supported. Use 'squares'."
                    });
                }

                string validationError = ValidateBoardDto(boardDto);
                if (!string.IsNullOrEmpty(validationError))
                {
                    return BadRequest(new
                    {
                        error = "Invalid request data",
                        message = validationError
                    });
                }

                gameEngine.InitializeBoard(boardDto.Size, boardDto.Data, boardDto.NextPlayerColor);
                var nextMove = gameEngine.GetNextMove();

                return Ok(nextMove);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "Internal server error",
                    message = ex.Message
                });
            }
        }

        [HttpPost("{rules}/gameStatus")]
        public IActionResult GetGameStatus(string rules, [FromBody] BoardDto boardDto)
        {
            try
            {
                if (rules != "squares")
                {
                    return BadRequest(new
                    {
                        error = "Unsupported game rules",
                        message = $"Rules '{rules}' are not supported. Use 'squares'."
                    });
                }

                string validationError = ValidateBoardDto(boardDto);
                if (!string.IsNullOrEmpty(validationError))
                {
                    return BadRequest(new
                    {
                        error = "Invalid request data",
                        message = validationError
                    });
                }

                gameEngine.InitializeBoard(boardDto.Size, boardDto.Data, boardDto.NextPlayerColor);
                var gameStatus = gameEngine.GetGameStatus();

                return Ok(gameStatus);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "Internal server error",
                    message = ex.Message
                });
            }
        }

        private string ValidateBoardDto(BoardDto boardDto)
        {
            if (boardDto == null)
            {
                return "Board data is required";
            }

            if (boardDto.Size <= 2)
            {
                return "Invalid board size";
            }

            if (string.IsNullOrEmpty(boardDto.Data))
            {
                return "Invalid board data";
            }

            if (boardDto.Data.Length != boardDto.Size * boardDto.Size)
            {
                return "Board data length does not match board size";
            }

            if (boardDto.NextPlayerColor != 'b' && boardDto.NextPlayerColor != 'w')
            {
                return "Invalid next player color";
            }

            foreach (char c in boardDto.Data)
            {
                if (c != ' ' && c != 'b' && c != 'w')
                {
                    return "Invalid character in board data";
                }
            }

            return null;
        }
    }
}