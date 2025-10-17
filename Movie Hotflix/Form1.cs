using System;
using System.Drawing;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Movie_Hotflix
{
    public partial class Form1 : Form
    {
        Genres genres { get; set; }
        HttpClient client { get; set; }
        int currentPage = 1;
        int currentGenreId = 0;

        public Form1()
        {
            InitializeComponent();
            client = new HttpClient();
            this.Load += Form1_Load;
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                genres = await MovieApi.GetGenreList();
                foreach (var genre in genres.genres)
                    cmbGenres.Items.Add(genre.name);

                var movies = await MovieApi.GetPopularMovies(currentPage);
                await SetLsMovie(movies);
            }
            catch { }
        }

        private async Task SetLsMovie(Movies movies)
        {
            try
            {
                lvMovies.Items.Clear();
                imageList1.Images.Clear();

                if (movies?.Results == null) return;

                for (int i = 0; i < movies.Results.Count && i < 20; i++)
                {
                    var movie = movies.Results[i];
                    if (string.IsNullOrEmpty(movie.poster_path)) continue;

                    try
                    {
                        string imageUrl = $"https://image.tmdb.org/t/p/w200{movie.poster_path}";
                        byte[] imageData = await client.GetByteArrayAsync(imageUrl);
                        using (MemoryStream ms = new MemoryStream(imageData))
                            imageList1.Images.Add(Image.FromStream(ms));

                        var item = new ListViewItem(movie.title, i) { Tag = movie };
                        lvMovies.Items.Add(item);
                    }
                    catch { continue; }
                }
            }
            catch { }
        }

        private async void cmbGenres_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                var selectedGenre = genres.genres[cmbGenres.SelectedIndex];
                currentGenreId = selectedGenre.id;
                currentPage = 1;
                var movies = await MovieApi.GetMoviesByGenre(currentGenreId, currentPage);
                await SetLsMovie(movies);
            }
            catch { }
        }

        private async void btnNext_Click(object sender, EventArgs e)
        {
            try
            {
                currentPage++;
                Movies movies = currentGenreId == 0
                    ? await MovieApi.GetPopularMovies(currentPage)
                    : await MovieApi.GetMoviesByGenre(currentGenreId, currentPage);
                lblPageInfo.Text = $"Page: {currentPage}";
                await SetLsMovie(movies);
            }
            catch { }
        }

        private async void btnPrev_Click(object sender, EventArgs e)
        {
            try
            {
                if (currentPage > 1) currentPage--;
                Movies movies = currentGenreId == 0
                    ? await MovieApi.GetPopularMovies(currentPage)
                    : await MovieApi.GetMoviesByGenre(currentGenreId, currentPage);
                lblPageInfo.Text = $"Page: {currentPage}";
                await SetLsMovie(movies);
            }
            catch { }
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtSearch.Text)) return;
                currentPage = 1;
                lblPageInfo.Text = $"Page: {currentPage}";
                var movies = await MovieApi.GetMoviesByName(txtSearch.Text);
                await SetLsMovie(movies);
            }
            catch { }
        }

        private void lvMovies_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (lvMovies.SelectedItems.Count == 0) return;
                var movie = (Movie)lvMovies.SelectedItems[0].Tag;
                new Form2(movie).ShowDialog();
            }
            catch { }
        }
    }
}
