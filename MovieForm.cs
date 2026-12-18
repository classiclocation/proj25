public class MovieForm : Form
{
    private PictureBox poster = new PictureBox { Left = 20, Top = 20, Width = 210, Height = 315, SizeMode = PictureBoxSizeMode.Zoom };
    private Label title = new Label { Left = 250, Top = 20, Width = 450, Height = 65, Font = new Font("Segoe UI", 15, FontStyle.Bold), UseMnemonic = false };
    private Label genres = new Label { Left = 250, Top = 85, Width = 450, Height = 50 };
    private TextBox description = new TextBox { Left = 250, Top = 140, Width = 450, Height = 195, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical };
    private Label heading = new Label { Left = 20, Top = 355, Width = 680, Text = "Similar movies" };
    private ListBox similar = new ListBox { Left = 20, Top = 385, Width = 680, Height = 115, HorizontalScrollbar = true };
    private int movieId;

    public MovieForm(Movie movie)
    {
        Text = "Movie details";
        Font = new Font("Segoe UI", 10);
        ClientSize = new Size(720, 520);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        Controls.AddRange(new Control[] { poster, title, genres, description, heading, similar });

        movieId = movie.id;
        title.Text = movie.ToString();
        description.Text = "Loading movie details";
        Shown += LoadMovie;
        similar.DoubleClick += OpenSimilarMovie;
    }

    private async void LoadMovie(object? sender, EventArgs e)
    {
        try
        {
            Movie movie = await MovieApi.GetMovieById(movieId);
            if (IsDisposed) return;

            title.Text = movie.ToString();
            genres.Text = "Genres: " + string.Join(" | ", movie.genres.Select(g => Movie.DisplayText(g.name)));
            description.Text = Movie.DisplayText(movie.overview);
            if (string.IsNullOrWhiteSpace(description.Text))
                description.Text = "No English description available";

            if (!string.IsNullOrEmpty(movie.poster_path))
                poster.LoadAsync("https://image.tmdb.org/t/p/w342" + movie.poster_path);
        }
        catch (Exception error)
        {
            if (!IsDisposed) description.Text = MovieApi.ErrorMessage(error);
            return;
        }

        try
        {
            Movies result = await MovieApi.GetSimilarMovies(movieId);
            if (IsDisposed) return;

            foreach (Movie movie in result.Results.Take(5))
                similar.Items.Add(movie);

            if (similar.Items.Count == 0)
                heading.Text = "No similar movies found";
        }
        catch (Exception error)
        {
            if (!IsDisposed) heading.Text = MovieApi.ErrorMessage(error);
        }
    }

    private void OpenSimilarMovie(object? sender, EventArgs e)
    {
        if (similar.SelectedItem is Movie movie)
        {
            using MovieForm form = new MovieForm(movie);
            form.ShowDialog(this);
        }
    }
}
