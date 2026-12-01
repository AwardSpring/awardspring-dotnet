using AwardSpring.Net.Core;

namespace AwardSpring.Net;

public partial interface IStudentImportsClient
{
    /// <summary>
    /// Send the file as a multipart form with one field, `file`, holding a `.csv`. The import uses the
    /// column mapping your institution saved on the Import page, so the file's header row must match it: a column
    /// the mapping expects but the file lacks, or a column the file has that the mapping does not know, is turned
    /// down at once with `400 validation_failed` naming each column, and nothing is stored. A column the mapping
    /// marks as ignored may be left out of the file, and is not turned down when it is present.
    ///
    ///
    /// The answer is `202` with a `student_import` as soon as the file is accepted; the import runs in the
    /// background. Read it with `GET /api/v1/student-imports/{importId}` and wait at least its
    /// `suggested_wait_seconds` between reads. The Import page lists the import as started by API.
    ///
    ///
    /// An empty file, a file that is not a `.csv` and a file that cannot be read are turned down with
    /// `400 validation_failed` saying which. A file over the size limit is turned down with `413`, and the
    /// message states the limit. If an import is already running for your institution the answer is
    /// `409 student_import_in_progress` and no second import starts.
    ///
    ///
    /// Send an `Idempotency-Key` header so a retry returns the first import instead of starting another. Send
    /// `dry_run` to run every check without storing or starting anything; the answer then has a null `id`.
    /// </summary>
    WithRawResponseTask<StudentImportV1> CreateAsync(
        CreateStudentImportsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns the import's status and the same counts the Import page shows. While it is `queued` or
    /// `running` the answer carries `suggested_wait_seconds`, how long to wait before reading it again.
    /// Once it is `finished` or `failed` it carries `finished_at`. Only an import started through the
    /// API can be read; any other ID, including another institution's, returns `404 student_import_not_found`.
    /// </summary>
    WithRawResponseTask<StudentImportV1> GetAsync(
        GetStudentImportsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns the rows of the import's file that did not import, a page at a time in the standard list envelope,
    /// with the same wording the Import page and its download show. `import_id` is required. A row that failed
    /// because its email belongs to an existing account with no student ID is `email_conflict`; any other is `other`,
    /// including a row whose email belongs to an account that has a different student ID. When the
    /// whole import failed, its reason is the import's `failure_reason`. Send the same `import_id` on every
    /// page: it is recorded in the cursor. An ID that names no import of yours returns
    /// `404 student_import_not_found`.
    /// </summary>
    Task<Pager<StudentImportProblemV1>> ListProblemsAsync(
        ListProblemsStudentImportsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
