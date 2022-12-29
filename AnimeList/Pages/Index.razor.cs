using AnimeList.Models;
using AnimeList.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace AnimeList.Pages
{
    public partial class Index
    {
        private AnimeIndex[]? animes;

        private int min = 1;

        private int minsup = 4;

        private int max =8;

        private List<Anime>? animespre = new();
        private int currentPage = 1;
        private const int pageSize = 4;

        [Inject]
        public HttpClient Http { get; set; }

        [Inject]
        public NavigationManager NavigationManager { get; set; }

        [Inject]
        public IDataService DataService { get; set; }

        protected override async Task OnInitializedAsync()
        {
            animes = await Http.GetFromJsonAsync<AnimeIndex[]>($"{NavigationManager.BaseUri}data-car.json");
            animespre = await DataService.All();
        }

        private void Augmenter()
        {
            min++;
            minsup++;
            if (currentPage < animespre.Count() / pageSize)
                currentPage++;
        }

        private void Diminuer()
        {
            min--;
            minsup--;
            if (currentPage > 1)
                currentPage--;
        }

        private List<Anime>? animes2 => animespre.Skip((currentPage - 1) * pageSize).Take(pageSize).ToList();
    }
}
