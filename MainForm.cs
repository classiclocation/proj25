public class MainForm : Form
{
    private TextBox search = new TextBox { Left = 20, Top = 20, Width = 265, PlaceholderText = "Movie title" };
    private TextBox year = new TextBox { Left = 295, Top = 20, Width = 65, PlaceholderText = "Year", MaxLength = 4 };
    private Button find = new Button { Left = 370, Top = 18, Width = 95, Height = 30, Text = "Search" };
    private ComboBox genres = new ComboBox { Left = 475, Top = 20, Width = 185, DropDownStyle = ComboBoxStyle.DropDownList };
    private ListBox movies = new ListBox { Left = 20, Top = 65, Width = 640, Height = 400, HorizontalScrollbar = true };
    private Label status = new Label { Left = 20, Top = 475, Width = 640, Height = 28 };
    private Button previous = new Button { Left = 20, Top = 510, Width = 100, Height = 34, Text = "Previous" };
    private Button next = new Button { Left = 130, Top = 510, Width = 100, Height = 34, Text = "Next" };
    private Button open = new Button { Left = 520, Top = 510, Width = 140, Height = 34, Text = "Movie details" };

    private int page = 1;
    private string movieName = "";
    private int movieYear;

    public MainForm()
    {
        Text = "Movie Hotflix";
        Font = new Font("Segoe UI", 10);
        ClientSize = new Size(680, 565);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Controls.AddRange(new Control[] { search, year, find, genres, movies, status, previous, next, open });

        genres.DisplayMember = "name";
        genres.Items.Add(new Genre { name = "All genres" });
        genres.SelectedIndex = 0;
        AcceptButton = find;

        Shown += async (sender, e) => await LoadMovies();
        find.Click += SearchClick;
        genres.SelectionChangeCommitted += GenreChanged;
        previous.Click += async (sender, e) => { page--; await LoadMovies(); };
        next.Click += async (sender, e) => { page++; await LoadMovies(); };
        open.Click += OpenMovie;
        movies.DoubleClick += OpenMovie;
    }

    private async void SearchClick(object? sender, EventArgs e)
    {
        int value = 0;
        if (year.Text != "" && (search.Text.Trim() == "" || !int.TryParse(year.Text, out value) || value < 1000))
        {
            status.Text = "Enter a movie title and a four-digit year or leave the year empty";
            return;
        }

        movieName = search.Text.Trim();
        movieYear = value;
        genres.SelectedIndex = 0;
        page = 1;
        await LoadMovies();
    }

    private async void GenreChanged(object? sender, EventArgs e)
    {
        search.Clear();
        year.Clear();
        movieName = "";
        movieYear = 0;
        page = 1;
        await LoadMovies();
    }

    private async Task LoadMovies()
    {
        find.Enabled = genres.Enabled = previous.Enabled = next.Enabled = open.Enabled = false;
        movies.Items.Clear();
        status.Text = "Loading movies";

        try
        {
            if (genres.Items.Count == 1)
            {
                Genres list = await MovieApi.GetGenreList();
                if (IsDisposed) return;
                foreach (Genre genre in list.genres)
                {
                    genre.name = Movie.DisplayText(genre.name);
                    genres.Items.Add(genre);
                }
            }

            Movies result;
            if (movieYear > 0)
                result = await MovieApi.GetMoviesByYearAndName(movieName, movieYear, page);
            else if (movieName != "")
                result = await MovieApi.GetMoviesByName(movieName, page);
            else if (genres.SelectedItem is Genre selected && selected.id > 0)
                result = await MovieApi.GetMoviesByGenre(selected.id, page);
            else
                result = await MovieApi.GetPopularMovies(page);

            if (IsDisposed) return;
            foreach (Movie movie in result.Results.Take(20))
                movies.Items.Add(movie);

            int pages = Math.Min(result.Total_Pages, 500);
            if (movies.Items.Count == 0)
                status.Text = "No movies found";
            else
            {
                movies.SelectedIndex = 0;
                open.Enabled = true;
                status.Text = $"Page {page} of {pages}     |     {result.Total_Results} movies     |     TMDb";
            }
            next.Enabled = page < pages;
        }
        catch (Exception error)
        {
            if (!IsDisposed) status.Text = MovieApi.ErrorMessage(error);
        }
        finally
        {
            if (!IsDisposed)
            {
                find.Enabled = genres.Enabled = true;
                previous.Enabled = page > 1;
            }
        }
    }

    private void OpenMovie(object? sender, EventArgs e)
    {
        if (movies.SelectedItem is Movie movie)
        {
            using MovieForm form = new MovieForm(movie);
            form.ShowDialog(this);
        }
    }
}
