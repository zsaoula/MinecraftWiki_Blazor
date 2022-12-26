using AnimeList.Factories;
using AnimeList.Models;
using AnimeList.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Extensions.Localization;

namespace AnimeList.Pages
{
    public partial class Edit
    {
        [Inject]
        public IStringLocalizer<Add> Localizer { get; set; }
        [Parameter]
        public int Id { get; set; }

        /// <summary>
        /// The default enchant categories.
        /// </summary>
        private List<string> Genres = new List<string>() { "Comedie", "Surnaturel", "Sport", "Combat", "Romance" };

        /// <summary>
        /// The default repair with.
        /// </summary>
        private List<string> Sources = new List<string>() { "Manga", "LightNovel", "Anime", "Film" };

        private List<string> Status = new List<string>() { "En cours", "Terminé", "En attente", "Inconnue" };

        /// <summary>
        /// The current item model
        /// </summary>
        private AnimeModel animeModel = new()
        {
            Sources = new List<string>(),
            Genres = new List<string>(),
            Status = new List<string>()
        };

        [Inject]
        public IDataService DataService { get; set; }

        [Inject]
        public NavigationManager NavigationManager { get; set; }

        [Inject]
        public IWebHostEnvironment WebHostEnvironment { get; set; }

        protected override async Task OnInitializedAsync()
        {
            var item = await DataService.GetById(Id);

            var fileContent = await File.ReadAllBytesAsync($"{WebHostEnvironment.WebRootPath}/images/default.png");

            //if (File.Exists($"{WebHostEnvironment.WebRootPath}/images/{animeModel.Titre}.png"))
            //{
            //    fileContent = await File.ReadAllBytesAsync($"{WebHostEnvironment.WebRootPath}/images/{item.Titre}.png");
            //}

            // Set the model with the item
            animeModel = ItemFactory.ToModel(item, fileContent);

            //// Set the model with the item
            //animeModel = new AnimeModel
            //{
            //    Id = item.Id,
            //    Titre = item.Titre,
            //    Producteurs = item.Producteurs,
            //    Genres = item.Genres,
            //    Status = item.Status,
            //    Sources = item.Sources,
            //    Episodes = item.Episodes,
            //    DateParution = item.DateParution,
            //    ImageContent = fileContent
            //};
        }

        private async void HandleValidSubmit()
        {
            await DataService.Update(Id, animeModel);

            NavigationManager.NavigateTo("list");
        }

        private async Task LoadImage(InputFileChangeEventArgs e)
        {
            // Set the content of the image to the model
            using (var memoryStream = new MemoryStream())
            {
                await e.File.OpenReadStream().CopyToAsync(memoryStream);
                animeModel.ImageContent = memoryStream.ToArray();
            }
        }

        private void OnGenresChange(string genre, object checkedValue)
        {
            if ((bool)checkedValue)
            {
                if (!animeModel.Genres.Contains(genre))
                {
                    animeModel.Genres.Add(genre);
                }

                return;
            }

            if (animeModel.Genres.Contains(genre))
            {
                animeModel.Genres.Remove(genre);
            }
        }

        private void OnSourcesChange(string source, object checkedValue)
        {
            if ((bool)checkedValue)
            {
                if (!animeModel.Sources.Contains(source))
                {
                    animeModel.Sources.Add(source);
                }

                return;
            }

            if (animeModel.Sources.Contains(source))
            {
                animeModel.Sources.Remove(source);
            }
        }

        private void OnStatusChange(string status, object checkedValue)
        {
            if ((bool)checkedValue)
            {
                if (!animeModel.Status.Contains(status))
                {
                    animeModel.Status.Add(status);
                }

                return;
            }

            if (animeModel.Status.Contains(status))
            {
                animeModel.Status.Remove(status);
            }
        }
    }
}
