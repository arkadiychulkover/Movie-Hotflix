using Microsoft.VisualBasic.Devices;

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
            genres = await MovieApi.GetGenreList();
            foreach (var genre in genres.genres)
                cmbGenres.Items.Add(genre.name);

            var movies = await MovieApi.GetPopularMovies(currentPage);
            await SetLsMovie(movies);
        }

        private async Task SetLsMovie(Movies movies)
        {
            lvMovies.Items.Clear();
            imageList1.Images.Clear();
            for (int i = 0; i < movies.Results.Count && i < 20; i++)
            {
                var movie = movies.Results[i];
                string imageUrl = $"https://image.tmdb.org/t/p/w200{movie.poster_path}";
                byte[] imageData = await client.GetByteArrayAsync(imageUrl);
                using (MemoryStream ms = new MemoryStream(imageData))
                {
                    imageList1.Images.Add(Image.FromStream(ms));
                }
                var item = new ListViewItem(movie.title, i);
                item.Tag = movie;
                lvMovies.Items.Add(item);
            }
        }

        private async void cmbGenres_SelectedIndexChanged(object sender, EventArgs e)
        {
            var selectedGenre = genres.genres[cmbGenres.SelectedIndex];
            currentGenreId = selectedGenre.id;
            currentPage = 1;
            var movies = await MovieApi.GetMoviesByGenre(currentGenreId, currentPage);
            await SetLsMovie(movies);
        }

        private async void btnNext_Click(object sender, EventArgs e)
        {
            currentPage++;
            Movies movies;
            if (currentGenreId == 0)
                movies = await MovieApi.GetPopularMovies(currentPage);
            else
                movies = await MovieApi.GetMoviesByGenre(currentGenreId, currentPage);

            lblPageInfo.Text = $"Page: {currentPage}";
            await SetLsMovie(movies);
        }

        private async void btnPrev_Click(object sender, EventArgs e)
        {
            if (currentPage > 1)
                currentPage--;
            Movies movies;
            if (currentGenreId == 0)
                movies = await MovieApi.GetPopularMovies(currentPage);
            else
                movies = await MovieApi.GetMoviesByGenre(currentGenreId, currentPage);

            lblPageInfo.Text = $"Page: {currentPage}";
            await SetLsMovie(movies);
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            string name = txtSearch.Text;
            if (name == "")
                return;

            currentPage = 1;
            lblPageInfo.Text = $"Page: {currentPage}";

            var movies = await MovieApi.GetMoviesByName(name);
            await SetLsMovie(movies);
        }

        private void lvMovies_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvMovies.SelectedItems.Count == 0)
                return;
            var selectedItem = lvMovies.SelectedItems[0];
            var movie = (Movie)selectedItem.Tag;

            var form = new Form2(movie);
            form.ShowDialog();
        }
    }
}
