using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;
using Tienda.Carrito.Core.DTOs;
using Tienda.Carrito.Core.Interfaces;

namespace Tienda.Carrito.Infr.Services
{
    public class CatalogoService : ICatalogoService
    {
        private readonly HttpClient _httpClient;

        public CatalogoService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ProductoCatalogoDTO?> ObtenerProductoAsync(int productoId)
        {
            // Hacemos un GET a la API de Catálogo (ej. https://localhost:7145/api/Productos/1)
            var response = await _httpClient.GetAsync($"api/Productos/{productoId}");

            if (!response.IsSuccessStatusCode) return null;

            return await response.Content.ReadFromJsonAsync<ProductoCatalogoDTO>();
        }
    }
}
