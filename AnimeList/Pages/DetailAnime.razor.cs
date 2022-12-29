using AnimeList.Models;
using AnimeList.Services;
using Blazorise;
using Microsoft.AspNetCore.Components;

namespace AnimeList.Pages
{
    public partial class DetailAnime
    {

        private Anime anime;

        [Parameter]
        public int Id { get; set; }


        [Inject]
        public NavigationManager NavigationManager { get; set; }

        [Inject]
        public IDataService DataService { get; set; }

        protected override async Task OnInitializedAsync()
        {
            anime = await DataService.GetById(Id);
        }

        void Cancel()
        {
            NavigationManager.NavigateTo("/");
        }
    }
}
