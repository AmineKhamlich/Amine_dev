using System;
using System.ComponentModel.DataAnnotations;
using AutoMapper;

namespace BibliotecaAPI.DTOs
{
    public class LibroDTO
    {
        public int Id { get; set; }
        public required string Titulo { get; set; }

    }
}
