public class Track {
    public string Artist;
    public string Album;
    public int Year;
    public int TracksCount { get; private set; }
    public Track(string artist, string album, int year, int tracksCount) {
        Artist = artist;
        Album = album;
        Year = year;
        TracksCount = tracksCount;
    }
    public void AddTracks(int n) {
        if (n <= 0) {
            return;
        }
        TracksCount += n;
    }

}