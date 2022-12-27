using AnimeList.Models;
using AnimeList.Services;
using Microsoft.AspNetCore.Components;

namespace AnimeList.Components
{
    public partial class CAnime
    {

        [Inject]
        public IDataService DataService { get; set; }

        [Inject]
        public NavigationManager NavigationManager { get; set; }

        [Parameter]
        public int id { get; set; }

        [Parameter]
        public Anime anime { get; set;  }

        protected override async Task OnInitializedAsync()
        {
            anime = await DataService.GetById(id);
        }

        private void NavigateTo()
        {
            NavigationManager.NavigateTo("vueAnime/" + anime.Id);
        }
    }
}
