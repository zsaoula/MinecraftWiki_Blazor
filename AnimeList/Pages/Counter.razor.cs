using AnimeList.Models;
using AnimeList.Services;
using Blazorise;
using Microsoft.AspNetCore.Components;

namespace AnimeList.Pages
{
    public partial class Counter
    {
        [Inject]
        public IDataService DataService { get; set; }

        private List<Anime> animes;

        private int totalAnime;


        protected override async Task OnInitializedAsync()
        {
            //animes = await DataService.All();
            totalAnime = await DataService.Count();
            animes = await DataService.List(1, totalAnime);
        }



        private static Task ItemDropped(DraggableDroppedEventArgs<Anime> dropItem)
        {
            dropItem.Item.Groupe = dropItem.DropZoneName;
            return Task.CompletedTask;
        }
    }
}
