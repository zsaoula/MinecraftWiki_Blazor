using Microsoft.AspNetCore.Components;
using SaveYourServer.Models;

namespace SaveYourServer.Pages
{
    public partial class List
    {
        private Server[] servers;

        [Inject]
        public HttpClient Http { get; set; }

        [Inject]
        public NavigationManager NavigationManager { get; set; }

        protected override async Task OnInitializedAsync()
        {
            servers = await Http.GetFromJsonAsync<Server[]>($"{NavigationManager.BaseUri}fake-data.json");
        }
    }
}
