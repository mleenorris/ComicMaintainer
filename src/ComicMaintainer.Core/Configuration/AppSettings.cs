namespace ComicMaintainer.Core.Configuration;

/// <summary>
/// Application configuration settings
/// </summary>
public class AppSettings
{
    /// <summary>
    /// The filename format used until one is configured. <c>{format}</c> and
    /// <c>{volume_label}</c> keep Annuals, Specials and the volumes of a series with the same name
    /// apart ("Green Lantern Annual (1990) - Chapter 0001"); they render empty when they do not apply.
    /// </summary>
    public const string DefaultFilenameFormat = "{series} {format} {volume_label} - Chapter {issue}";

    /// <summary>
    /// The default before <c>{format}</c> and <c>{volume_label}</c> existed. A setting that still
    /// holds it, the shipped appsettings.json or an untouched saved setting, reads as
    /// <see cref="DefaultFilenameFormat"/>, which renders the same names plus the volume and kind.
    /// </summary>
    public const string LegacyDefaultFilenameFormat = "{series} - Chapter {issue}";

    /// <summary>
    /// The default of 3.0.9, before <c>{format}</c> replaced <c>{annual}</c>; read as
    /// <see cref="DefaultFilenameFormat"/>, which renders the same names and Specials too.
    /// </summary>
    public const string AnnualDefaultFilenameFormat = "{series} {annual} {volume_label} - Chapter {issue}";

    /// <summary>
    /// The largest supported <see cref="IssueNumberPadding"/>: the number of digits in <see cref="int.MaxValue"/>.
    /// </summary>
    public const int MaxIssueNumberPadding = 10;

    public string WatchedDirectory { get; set; } = "/watched_dir";
    public string DuplicateDirectory { get; set; } = "/duplicates";
    public string ConfigDirectory { get; set; } = "/Config";
    public string TempFileDirectory { get; set; } = "/Config/temp";
    /// <summary>
    /// The rename template. <see cref="LegacyDefaultFilenameFormat"/> and
    /// <see cref="AnnualDefaultFilenameFormat"/> are read as <see cref="DefaultFilenameFormat"/>,
    /// from whatever source sets them.
    /// </summary>
    public string FilenameFormat
    {
        get => _filenameFormat;
        set => _filenameFormat = value?.Trim() is LegacyDefaultFilenameFormat or AnnualDefaultFilenameFormat
            ? DefaultFilenameFormat
            : value!;
    }

    private string _filenameFormat = DefaultFilenameFormat;

    /// <summary>
    /// The series folder template, such as <c>{series} ({volume_year})</c>. When set, processing
    /// and renaming move a file into the folder it renders, directly under
    /// <see cref="WatchedDirectory"/>, so every series keeps one consistently named folder
    /// (see <c>ComicFileProcessor.FormatFolderName</c> for the placeholders). Empty, the
    /// default, leaves every file in the folder it is in.
    /// </summary>
    public string FolderFormat { get; set; } = string.Empty;

    /// <summary>
    /// Number of digits the <c>{issue}</c> placeholder is zero-padded to, from 0 to
    /// <see cref="MaxIssueNumberPadding"/>. Filenames clamp configured values outside that range.
    /// </summary>
    public int IssueNumberPadding { get; set; } = 4;
    public int MaxWorkers { get; set; } = 4;
    public int LogMaxBytes { get; set; } = 10485760; // 10MB
    public string? BasePath { get; set; }
    
    // User/Group settings for Docker
    public int PUID { get; set; } = 99;
    public int PGID { get; set; } = 100;
    
    // File watcher settings
    public int WatcherFileStabilityDelaySeconds { get; set; } = 30;
    public int WatcherDirectoryScanDelaySeconds { get; set; } = 2;
    public bool WatcherEnableRename { get; set; } = true;
    public bool WatcherEnableNormalize { get; set; } = true;

    /// <summary>
    /// Whether writing tags to a CBR, RAR or ZIP archive converts it to CBZ. Only CBZ files are
    /// rewritten in place. When true (the default), a metadata write to any other archive writes
    /// the tagged archive as a new <c>.cbz</c> next to it, moves the file's library record (its
    /// processing state, per-user read status and reading progress) to the new path and deletes
    /// the original. When false, those archives are never rewritten: tag edits made in the app
    /// are kept in the database only, and normalize leaves the archive as it is.
    /// </summary>
    public bool ConvertRarToCbzOnWrite { get; set; } = true;

    /// <summary>
    /// Size (in kilobytes) of the FileSystemWatcher internal buffer. A larger buffer lets the
    /// watcher hold more pending file-system events before the OS drops them, which is important
    /// when a large batch of files arrives at once. The OS caps this at 64 KB and the default of
    /// 8 KB overflows easily under bursty loads. Overflows are still recovered via a directory
    /// rescan, but a larger buffer avoids the overflow in the first place.
    /// </summary>
    public int WatcherInternalBufferSizeKB { get; set; } = 64;
    
    // Database cleanup settings
    public int DatabaseCleanupIntervalHours { get; set; } = 12;

    /// <summary>The largest accepted <see cref="StaleCleanupMaxRemovalPercent"/>.</summary>
    public const int MaxStaleCleanupRemovalPercent = 100;

    /// <summary>The largest accepted <see cref="StaleCleanupMissingGraceHours"/> (30 days).</summary>
    public const int MaxStaleCleanupMissingGraceHours = 720;

    /// <summary>
    /// Largest share (percent of all tracked files) that one stale-entry cleanup may delete
    /// without explicit confirmation. A run that would delete more is skipped and logged, so
    /// a library mount that is missing or only partly available cannot wipe the database.
    /// Removals of at most <c>FileStoreService.StaleCleanupAlwaysAllowedRemovals</c> rows are
    /// never blocked, so small libraries can still be tidied. 100 disables the guard.
    /// </summary>
    public int StaleCleanupMaxRemovalPercent { get; set; } = 10;

    /// <summary>
    /// How long (hours) a tracked file must have been missing, as seen by two cleanup runs at
    /// least this far apart, before a cleanup deletes its row. The first run that cannot find
    /// the file only stamps <c>MissingSince</c>, so even 0 takes a second run; a file that
    /// reappears in the meantime keeps its row and everything stored on it. A manual cleanup
    /// asks for confirmation before deleting a file that has not been missing this long.
    /// </summary>
    public int StaleCleanupMissingGraceHours { get; set; } = 6;

    /// <summary>
    /// Optional path of a file that must exist before any stale-entry cleanup runs, relative
    /// to <see cref="WatchedDirectory"/> (or absolute). Create it on the library share (for
    /// example <c>.comicmaintainer-library</c>) so the cleanup can tell a mounted library
    /// from an empty mount point. Empty disables the check.
    /// </summary>
    public string? StaleCleanupSentinelFile { get; set; }

    /// <summary>The largest accepted <see cref="ProcessingHistoryRetentionDays"/> (10 years).</summary>
    public const int MaxProcessingHistoryRetentionDays = 3650;

    /// <summary>The largest accepted <see cref="ProcessingHistoryMaxEntries"/>.</summary>
    public const int MaxProcessingHistoryEntries = 10_000_000;

    /// <summary>
    /// Processing-history entries older than this many days are pruned by the scheduled
    /// database cleanup. 0 keeps entries regardless of age.
    /// </summary>
    public int ProcessingHistoryRetentionDays { get; set; } = 90;

    /// <summary>
    /// Upper bound on the number of processing-history entries kept; the oldest are pruned by
    /// the scheduled database cleanup. 0 disables the cap.
    /// </summary>
    public int ProcessingHistoryMaxEntries { get; set; } = 50000;

    // External series metadata / alias enrichment
    public bool EnableExternalSeriesMetadata { get; set; }
    public string? ComicVineApiKey { get; set; }
    public string ComicVineBaseUrl { get; set; } = "https://comicvine.gamespot.com/api";

    /// <summary>
    /// A Metron (metron.cloud) account, optional: with it, the ComicVine volume an issue is matched
    /// to is checked against Metron's own record of that volume (see <see cref="Interfaces.IMetronClient"/>).
    /// </summary>
    public string? MetronUsername { get; set; }

    /// <summary>The Metron account's password; a secret, never returned by the settings API.</summary>
    public string? MetronPassword { get; set; }

    /// <summary>
    /// A Metron API token (made on metron.cloud), preferred to the username and password: it is sent
    /// as a Bearer token, and can be revoked without changing the password. A secret, never returned
    /// by the settings API.
    /// </summary>
    public string? MetronApiToken { get; set; }

    public string MetronBaseUrl { get; set; } = "https://metron.cloud/api";

    // MangaDex metadata provider (manga and manhwa)
    public bool EnableMangaDexMetadata { get; set; }
    public string MangaDexBaseUrl { get; set; } = "https://api.mangadex.org";

    // AniList metadata provider (Manhwa and Manga)
    public bool EnableAniListMetadata { get; set; }
    public string AniListBaseUrl { get; set; } = "https://graphql.anilist.co";

    // Suwayomi (Tachiyomi server) download integration. When enabled, the
    // service can ask a Suwayomi server to download the issues a series is
    // missing. The finished chapters reach the library through the Suwayomi
    // download import (see SuwayomiDownloadsDirectory).
    public bool EnableSuwayomi { get; set; }

    /// <summary>
    /// When false (the default) sources Suwayomi flags as 18+ (NSFW) are left
    /// out of source listings and searches. An admin enables them here.
    /// </summary>
    public bool SuwayomiAllowAdultSources { get; set; }
    public string SuwayomiBaseUrl { get; set; } = "http://localhost:4567";

    /// <summary>Optional user name when the Suwayomi server requires basic auth.</summary>
    public string? SuwayomiUsername { get; set; }

    /// <summary>Optional password paired with <see cref="SuwayomiUsername"/>. Treated as a secret.</summary>
    public string? SuwayomiPassword { get; set; }

    /// <summary>
    /// Folder Suwayomi saves downloaded chapters into, as seen by this service
    /// (Suwayomi lays them out as <c>&lt;source&gt;/&lt;series&gt;/&lt;chapter&gt;.cbz</c>).
    /// When set, the "Suwayomi Download Import" scheduled job moves finished
    /// chapter archives out of it into <see cref="SuwayomiImportDirectory"/>.
    /// Must be an absolute path outside the watched, duplicate, config and
    /// temp directories. Empty disables the import.
    /// </summary>
    public string? SuwayomiDownloadsDirectory { get; set; }

    /// <summary>
    /// Library folder that imported Suwayomi chapters are moved into, one
    /// sub-folder per series. A relative path is resolved against
    /// <see cref="WatchedDirectory"/>; an absolute path must lie inside it.
    /// Empty means the watched directory itself. A chapter whose series
    /// already has a folder in the library is moved into that folder instead.
    /// </summary>
    public string? SuwayomiImportDirectory { get; set; }

    /// <summary>
    /// Client-side rate limit for MangaDex API requests. MangaDex enforces a
    /// global limit of 5 requests/second per IP; we default to 4/sec to leave
    /// headroom and avoid 429 responses.
    /// </summary>
    public int MangaDexRequestsPerSecond { get; set; } = 4;

    /// <summary>
    /// Client-side rate limit for AniList API requests. AniList's documented
    /// cap is 90 requests/minute, but the API is currently in a degraded
    /// state limited to 30/minute; we default to 28/min to leave headroom.
    /// </summary>
    public int AniListRequestsPerMinute { get; set; } = 28;

    /// <summary>
    /// Client-side request budget for the ComicVine API. ComicVine allows
    /// 200 requests per resource per hour (and blocks clients that send
    /// bursts), so the default of 180/hour leaves headroom. Requests are also
    /// spaced at least one second apart. Once the hourly budget is spent,
    /// ComicVine is skipped until it refills instead of queueing lookups.
    /// </summary>
    public int ComicVineRequestsPerHour { get; set; } = 180;

    /// <summary>
    /// Per-attempt timeout, in seconds, for a request to an external metadata
    /// provider (ComicVine, MangaDex, AniList). A provider that does not answer
    /// in time counts as failed, so it is skipped for a back-off period instead
    /// of holding up file processing. Clamped to 1-30 seconds.
    /// </summary>
    public int MetadataProviderTimeoutSeconds { get; set; } = 15;

    /// <summary>
    /// When true (the default), external metadata refreshes also try to
    /// download a series cover image from the chosen provider and persist it
    /// under <see cref="SeriesImageCacheDirectory"/>. Set to false to keep
    /// metadata-only refreshes (e.g. for limited-bandwidth deployments).
    /// </summary>
    public bool DownloadExternalSeriesImages { get; set; } = true;

    /// <summary>
    /// When true (the default), processing a file also fills its empty ComicInfo fields
    /// (Summary, Genre, Web, Count, Manga) from the series' provider match. A value already in
    /// the file or a Summary locked by a user is never changed, and files are not rewritten
    /// until they are next processed.
    /// </summary>
    public bool FillComicInfoFromProviders { get; set; } = true;

    /// <summary>
    /// Directory where downloaded and user-uploaded series cover images are
    /// stored. When empty, defaults to <c>{ConfigDirectory}/series-images</c>.
    /// Filenames inside this directory are derived from the normalized series
    /// key + a content hash; the directory is created lazily.
    /// </summary>
    public string? SeriesImageCacheDirectory { get; set; }

    /// <summary>
    /// Maximum size in bytes of a downloaded or uploaded series image.
    /// Defaults to 5 MiB; oversize payloads are rejected.
    /// </summary>
    public int SeriesImageMaxBytes { get; set; } = 5 * 1024 * 1024;

    /// <summary>
    /// Hard ceiling in bytes for the raw payload fetched when downloading an
    /// external series cover image. A source image larger than
    /// <see cref="SeriesImageMaxBytes"/> (but within this ceiling) is fetched
    /// and then downscaled to fit under <see cref="SeriesImageMaxBytes"/> so a
    /// large source image doesn't block the cover from being populated. Only
    /// payloads exceeding this ceiling are rejected. Defaults to 25 MiB.
    /// </summary>
    public int SeriesImageMaxDownloadBytes { get; set; } = 25 * 1024 * 1024;

    /// <summary>
    /// Maximum width or height, in pixels, of a stored series cover image.
    /// When an external download exceeds <see cref="SeriesImageMaxBytes"/> it
    /// is resized (preserving aspect ratio) so its largest dimension is at
    /// most this value before being re-encoded. Defaults to 2048.
    /// </summary>
    public int SeriesImageMaxDimension { get; set; } = 2048;

    /// <summary>
    /// When true (the default), every time a series cover image is set
    /// (user upload, provider apply, or background refresh download) a copy
    /// is also written into each on-disk folder that contains files for
    /// the series, named <c>cover.&lt;ext&gt;</c>. This lets external
    /// readers (Komga, Kavita, Calibre, file managers) display the same
    /// cover ComicMaintainer's UI shows. Set to false to leave series
    /// folders untouched.
    /// </summary>
    public bool WriteCoverToSeriesFolder { get; set; } = true;

    /// <summary>
    /// When true, every time a series cover image is set (user upload,
    /// provider apply, or background refresh download) a copy is also
    /// embedded inside the <em>first</em> comic archive of the series as a
    /// <c>cover.&lt;ext&gt;</c> entry. This lets readers that derive the
    /// series cover from the first issue's archive contents (rather than a
    /// sidecar file) display the same cover ComicMaintainer's UI shows.
    ///
    /// <para>Defaults to <c>true</c> so the provider/user series image is
    /// always persisted both as the on-disk folder sidecar
    /// (<see cref="WriteCoverToSeriesFolder"/>) and embedded into the first
    /// issue, keeping the downloaded cover authoritative everywhere instead
    /// of leaving the first issue's placeholder page in place. Unlike
    /// <see cref="WriteCoverToSeriesFolder"/>, this rewrites the comic
    /// archive in place; the write is idempotent (skipped when the archive
    /// already contains a byte-identical cover) and only ever targets
    /// writable CBZ archives. Set to <c>false</c> to leave the first issue
    /// archive untouched.</para>
    /// </summary>
    public bool WriteCoverToFirstArchive { get; set; } = true;

    /// <summary>
    /// Default preferred language (one of <c>en</c>, <c>ja</c>, <c>ko</c>,
    /// <c>zh</c>, or null/empty for "no preference") applied when a series
    /// has no per-series override. When a matching localized title is
    /// available, the library will show it in place of the canonical title.
    /// </summary>
    public string? DefaultPreferredLanguage { get; set; }

    /// <summary>
    /// When true (the default), the server caches the cover (page 1) bytes of
    /// every comic file it serves to the UI on disk under
    /// <see cref="FileCoverCacheDirectory"/>. Cached entries are validated
    /// against the source file's last-write-time and length on every request,
    /// so changes to the underlying archive automatically invalidate the
    /// cache. Set to false to bypass the cache and always extract page 1
    /// from the archive on demand.
    /// </summary>
    public bool FileCoverCacheEnabled { get; set; } = true;

    /// <summary>
    /// Directory where per-file cover thumbnails (page 1 of each comic
    /// archive) are cached. When empty, defaults to
    /// <c>{ConfigDirectory}/file-covers</c>. Filenames inside this directory
    /// are derived from a hash of the absolute file path; the directory is
    /// created lazily.
    /// </summary>
    public string? FileCoverCacheDirectory { get; set; }

    /// <summary>
    /// Soft cap on the total size of the file-cover cache directory in
    /// megabytes. When exceeded, the oldest entries (by last-access time)
    /// are pruned opportunistically on cache writes. Defaults to 512 MiB.
    /// </summary>
    public int FileCoverCacheMaxMegabytes { get; set; } = 512;

    // ---------------------------------------------------------------------
    // Email delivery (send-to-ereader)
    // ---------------------------------------------------------------------

    /// <summary>
    /// Hostname of the SMTP server used to email comics to saved ereader
    /// devices. When empty, email delivery is disabled and send requests are
    /// rejected with a clear error instead of being queued.
    /// </summary>
    public string? SmtpHost { get; set; }

    /// <summary>Port of the SMTP server. Defaults to 587 (submission/STARTTLS).</summary>
    public int SmtpPort { get; set; } = 587;

    /// <summary>Optional SMTP username. When empty the connection is unauthenticated.</summary>
    public string? SmtpUsername { get; set; }

    /// <summary>
    /// Optional SMTP password / app password. Stored in <c>user-settings.json</c>
    /// alongside the other settings and never returned by the settings API; the
    /// API only reports whether a password is configured.
    /// </summary>
    public string? SmtpPassword { get; set; }

    /// <summary>
    /// When true, connect using implicit TLS (SMTPS, usually port 465). When
    /// false the connection starts plaintext and STARTTLS is required before
    /// credentials or attachments are transmitted, unless
    /// <see cref="SmtpAllowInsecure"/> is also set.
    /// </summary>
    public bool SmtpUseSsl { get; set; }

    /// <summary>
    /// Opt-in escape hatch for a trusted local relay that offers no TLS at all.
    /// When true, and <see cref="SmtpUseSsl"/> is false, the connection is
    /// allowed to stay plaintext if the server does not advertise STARTTLS,
    /// which exposes credentials and attachments on the network. Defaults to
    /// false, which requires STARTTLS.
    /// </summary>
    public bool SmtpAllowInsecure { get; set; }

    /// <summary>Envelope/from address used for outgoing comic emails.</summary>
    public string? EmailFromAddress { get; set; }

    /// <summary>Display name used for outgoing comic emails.</summary>
    public string EmailFromName { get; set; } = "ComicMaintainer";

    /// <summary>
    /// Maximum size, in megabytes, of a whole comic email as the SMTP server
    /// measures it: the attachment once base64 encoded (about 37% larger than
    /// the file) plus headers. Providers enforce their limits on this encoded
    /// size (most cap at 25 MB), so with the default of 25 a book can be about
    /// 18 MB. Converted books are recompressed to fit; anything still larger is
    /// failed with a clear message rather than being handed to the SMTP server,
    /// which would reject it anyway.
    /// </summary>
    public int EmailMaxAttachmentMegabytes { get; set; } = 25;

    /// <summary>
    /// Most comic emails sent in any rolling 60-minute window. Deliveries over
    /// the limit stay pending until a slot frees up. 0 (the default) disables
    /// the limit. A condensed book counts as one email; test emails are not
    /// limited.
    /// </summary>
    public int EmailMaxSendsPerHour { get; set; }

    /// <summary>
    /// Most comic emails sent in any rolling 24-hour window. Deliveries over
    /// the limit stay pending until a slot frees up. 0 (the default) disables
    /// the limit.
    /// </summary>
    public int EmailMaxSendsPerDay { get; set; }

    /// <summary>
    /// Minimum number of seconds between two comic emails, so a large batch is
    /// spread out instead of arriving at the mail server all at once. 0 (the
    /// default) sends back to back.
    /// </summary>
    public int EmailMinSecondsBetweenSends { get; set; }

    // ---------------------------------------------------------------------
    // Automated error reporting (field errors -> GitHub issues)
    // ---------------------------------------------------------------------

    /// <summary>
    /// Master switch for filing GitHub issues when the application logs an
    /// error in the field. Defaults to <c>false</c> and must be turned on
    /// explicitly.
    /// <para>ComicMaintainer is self-hosted: error text originates on someone
    /// else's machine and describes their library. Shipping that anywhere by
    /// default would be a privacy violation, so the operator has to opt in and
    /// supply a token. The destination is not a setting — reports always go to
    /// the project's own repository
    /// (<see cref="ErrorReporting.ErrorReportingDestination"/>), which is the
    /// only place anyone can act on them.</para>
    /// </summary>
    public bool ErrorReportingEnabled { get; set; }

    /// <summary>
    /// Token used to create issues on the project repository. Use a fine-grained
    /// PAT (or GitHub App installation token) scoped to <em>issues: write</em> on
    /// that repository and nothing else — this token lives on a machine that
    /// is, by definition, experiencing failures. Never returned by the settings
    /// API and never written to the log.
    /// </summary>
    public string? ErrorReportingGitHubToken { get; set; }

    /// <summary>
    /// Minimum log level that produces a report: <c>Error</c> (default) or
    /// <c>Fatal</c>. Anything below <c>Error</c> is rejected — warnings in this
    /// application are routine and would flood the issue tracker.
    /// </summary>
    public string ErrorReportingMinimumLevel { get; set; } = "Error";

    /// <summary>
    /// Hard cap on issues created in any rolling 24 hours. A single bad release
    /// can fail in dozens of distinct ways; this keeps the blast radius on the
    /// issue tracker bounded. Occurrences beyond the cap still update the local
    /// record, so nothing is lost. Defaults to 10.
    /// </summary>
    public int ErrorReportingMaxIssuesPerDay { get; set; } = 10;

    /// <summary>
    /// How long a fingerprint stays "already reported" before a recurrence is
    /// allowed to comment on its issue again. Defaults to 24 hours.
    /// </summary>
    public int ErrorReportingDedupeWindowHours { get; set; } = 24;

    /// <summary>
    /// Optional GitHub login to assign new issues to. Set this to the coding
    /// agent's login (for example <c>copilot-swe-agent</c>) to have it start
    /// work automatically. When assignment is rejected — the login is not a
    /// collaborator, or the agent is not enabled on the repository — the issue
    /// is still created unassigned rather than being lost.
    /// </summary>
    public string? ErrorReportingAssignee { get; set; }

    /// <summary>
    /// When true, a recurrence of an already-reported fingerprint adds a
    /// comment to the existing issue once the dedupe window has elapsed.
    /// Defaults to true; occurrence counts are tracked locally either way.
    /// </summary>
    public bool ErrorReportingCommentOnRecurrence { get; set; } = true;

    // ---------------------------------------------------------------------
    // Notifications and media-server rescans
    // ---------------------------------------------------------------------
    // One target of each type. A target does nothing until it is enabled, and the *Events
    // lists (comma-separated, see NotificationEventType) choose what it receives. Secrets, and
    // webhook URLs that carry a token, are never returned by the settings API or logged.

    /// <summary>Send notifications to an ntfy topic.</summary>
    public bool NotifyNtfyEnabled { get; set; }

    /// <summary>Base URL of the ntfy server, e.g. <c>https://ntfy.sh</c>.</summary>
    public string? NotifyNtfyUrl { get; set; }

    /// <summary>The ntfy topic to publish to.</summary>
    public string? NotifyNtfyTopic { get; set; }

    /// <summary>Optional ntfy access token. Never returned by the settings API.</summary>
    public string? NotifyNtfyToken { get; set; }

    /// <summary>Events sent to ntfy.</summary>
    public string NotifyNtfyEvents { get; set; } = Notifications.NotificationEventType.DefaultPushEvents;

    /// <summary>Send notifications to a Gotify server.</summary>
    public bool NotifyGotifyEnabled { get; set; }

    /// <summary>Base URL of the Gotify server.</summary>
    public string? NotifyGotifyUrl { get; set; }

    /// <summary>Gotify application token. Never returned by the settings API.</summary>
    public string? NotifyGotifyToken { get; set; }

    /// <summary>Events sent to Gotify.</summary>
    public string NotifyGotifyEvents { get; set; } = Notifications.NotificationEventType.DefaultPushEvents;

    /// <summary>Send notifications to a Discord webhook.</summary>
    public bool NotifyDiscordEnabled { get; set; }

    /// <summary>Discord webhook URL. It contains the webhook's token, so it is treated as a secret.</summary>
    public string? NotifyDiscordWebhookUrl { get; set; }

    /// <summary>Events sent to Discord.</summary>
    public string NotifyDiscordEvents { get; set; } = Notifications.NotificationEventType.DefaultPushEvents;

    /// <summary>POST notifications as JSON to a webhook.</summary>
    public bool NotifyWebhookEnabled { get; set; }

    /// <summary>Webhook URL. Such URLs often contain a token, so it is treated as a secret.</summary>
    public string? NotifyWebhookUrl { get; set; }

    /// <summary>Events sent to the webhook.</summary>
    public string NotifyWebhookEvents { get; set; } = Notifications.NotificationEventType.DefaultPushEvents;

    /// <summary>Ask Komga to rescan the library when files change.</summary>
    public bool NotifyKomgaEnabled { get; set; }

    /// <summary>Base URL of the Komga server.</summary>
    public string? NotifyKomgaUrl { get; set; }

    /// <summary>API key of a Komga administrator. Never returned by the settings API.</summary>
    public string? NotifyKomgaApiKey { get; set; }

    /// <summary>The Komga library to scan; every library when empty.</summary>
    public string? NotifyKomgaLibraryId { get; set; }

    /// <summary>Events that make Komga scan.</summary>
    public string NotifyKomgaEvents { get; set; } = Notifications.NotificationEventType.DefaultRescanEvents;

    /// <summary>Ask Kavita to rescan the library when files change.</summary>
    public bool NotifyKavitaEnabled { get; set; }

    /// <summary>Base URL of the Kavita server.</summary>
    public string? NotifyKavitaUrl { get; set; }

    /// <summary>Kavita Auth Key. Never returned by the settings API.</summary>
    public string? NotifyKavitaApiKey { get; set; }

    /// <summary>The Kavita library to scan (a number); every library when empty.</summary>
    public string? NotifyKavitaLibraryId { get; set; }

    /// <summary>Events that make Kavita scan.</summary>
    public string NotifyKavitaEvents { get; set; } = Notifications.NotificationEventType.DefaultRescanEvents;

    // ---------------------------------------------------------------------
    // File cover thumbnails
    // ---------------------------------------------------------------------

    /// <summary>
    /// Maximum width in pixels of the cover thumbnails stored in the
    /// file-cover cache and served by <c>/api/reader/cover</c>. Covers are
    /// downscaled (never upscaled) preserving aspect ratio. Set to 0 to keep
    /// the original page-1 bytes without re-encoding. Defaults to 480.
    /// </summary>
    public int FileCoverThumbnailMaxWidth { get; set; } = 480;

    /// <summary>
    /// Encoding of cover thumbnails: <c>webp</c> (default) or <c>jpeg</c>.
    /// Unknown values fall back to <c>webp</c>.
    /// </summary>
    public string FileCoverThumbnailFormat { get; set; } = "webp";

    /// <summary>
    /// Encoder quality (1-100) used for cover thumbnails. Defaults to 80.
    /// </summary>
    public int FileCoverThumbnailQuality { get; set; } = 80;

    // ---------------------------------------------------------------------
    // Database backups
    // ---------------------------------------------------------------------

    /// <summary>
    /// Directory where SQLite database backups are written. When empty,
    /// defaults to <c>{ConfigDirectory}/backups</c>. Backups contain every
    /// stored secret (password hashes, SMTP/ComicVine credentials), so keep
    /// this directory private.
    /// </summary>
    public string DatabaseBackupDirectory { get; set; } = string.Empty;

    /// <summary>
    /// Number of most recent backups kept when pruning (after every scheduled
    /// backup). Values below 1 disable pruning. Defaults to 7.
    /// </summary>
    public int DatabaseBackupRetention { get; set; } = 7;

    // ---------------------------------------------------------------------
    // OPDS catalog
    // ---------------------------------------------------------------------

    /// <summary>
    /// Whether the OPDS catalog under <c>/opds/v1.2/</c> is served, so that comic apps (Panels, Chunky, KOReader and
    /// others) can browse and read the library with HTTP Basic credentials. Off by default because it adds a way to
    /// sign in; while off, every <c>/opds</c> route answers 404.
    /// </summary>
    public bool OpdsEnabled { get; set; }
}
