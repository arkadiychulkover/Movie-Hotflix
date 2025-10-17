using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Movie_Hotflix
{
    public partial class Form2 : Form
    {
        private readonly HttpClient client = new HttpClient();
        private readonly int movieId;

        public Form2(Movie movie)
        {
            InitializeComponent();
            movieId = movie.id;
            this.Load += Form2_Load;
        }

        private async void Form2_Load(object sender, EventArgs e)
        {
            await LoadMovieDetails();
        }

        private async Task LoadMovieDetails()
        {
            pbPoster.SizeMode = PictureBoxSizeMode.Zoom;
            var details = await MovieApi.GetMovieById(movieId);

            if (!string.IsNullOrEmpty(details.poster_path))
                pbPoster.Load($"https://image.tmdb.org/t/p/w300{details.poster_path}");

            lblTitle.Text = details.title;
            lblYear.Text = $"Release date: {details.release_date}";
            lblRating.Text = $"Rating: {details.vote_average:F1}/10";
            txtDescription.Text = details.overview;

            lblGenres.Text = "Genres: " + string.Join(", ", details.genres.Select(g => g.name));

            var similar = await MovieApi.GetSimilarMovies(movieId);
            await LoadSimilarMovies(similar);
        }

        private async Task LoadSimilarMovies(Movies movies)
        {
            flpSimilarMovies.Items.Clear();
            imageList2.Images.Clear();
            for (int i = 0; i < movies.Results.Count && i < 8; i++)
            {
                var movie = movies.Results[i];
                string imgUrl = $"https://image.tmdb.org/t/p/w200{movie.poster_path}";
                try
                {
                    byte[] imgData = await client.GetByteArrayAsync(imgUrl);
                    using (MemoryStream ms = new MemoryStream(imgData))
                    {
                        imageList2.Images.Add(Image.FromStream(ms));
                    }

                    var item = new ListViewItem(movie.title, i);
                    item.Tag = movie;
                    flpSimilarMovies.Items.Add(item);
                }
                catch { }
            }

            flpSimilarMovies.ItemActivate += (s, e) =>
            {
                if (flpSimilarMovies.SelectedItems.Count == 0) return;
                var movie = (Movie)flpSimilarMovies.SelectedItems[0].Tag;
                new Form2(movie).ShowDialog();
            };
        }

    }
}
