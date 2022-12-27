using AnimeList.Models;
using AnimeList.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace AnimeList.Pages
{
    public partial class Index
    {
        private const int PageSize = 4;
        private AnimeIndex[]? animes;

        private List<Anime>? animespre;

        //private string selectedSlide = "2";

        [Inject]
        public HttpClient Http { get; set; }

        [Inject]
        public NavigationManager NavigationManager { get; set; }

        [Inject]
        internal IJSRuntime JavaScriptRuntime { get; set; }

        [Inject]
        public IDataService DataService { get; set; }

        protected override async Task OnInitializedAsync()
        {
            animes = await Http.GetFromJsonAsync<AnimeIndex[]>($"{NavigationManager.BaseUri}data-car.json");
            animespre = await DataService.List(1, PageSize);
        }
    }
}
