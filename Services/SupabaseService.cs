// Services/SupabaseService.cs
using Supabase;
using ProyectoDistribuidora2025.Models;

namespace ProyectoDistribuidora2025.Services
{
    public class SupabaseService
    {
        private static SupabaseService? _instance;
        private Client? _client;

        // Configuración de Supabase - Reemplaza con tus datos
        private const string SUPABASE_URL = "https://nslovcpniaogjsxxzycu.supabase.co";
        private const string SUPABASE_KEY = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6Im5zbG92Y3BuaWFvZ2pzeHh6eWN1Iiwicm9sZSI6ImFub24iLCJpYXQiOjE3Mjk2NjA4MjMsImV4cCI6MjA0NTIzNjgyM30.Bwf4kOhyFOWb6D_fTSpQ7M_-WuvsDHor9umrMsI5ivU";

        private SupabaseService() { }

        public static SupabaseService Instance
        {
            get
            {
                _instance ??= new SupabaseService();
                return _instance;
            }
        }

        public async Task<Client> GetClientAsync()
        {
            if (_client == null)
            {
                var options = new SupabaseOptions
                {
                    AutoConnectRealtime = true
                };

                _client = new Client(SUPABASE_URL, SUPABASE_KEY, options);
                await _client.InitializeAsync();
            }

            return _client;
        }
    }
}