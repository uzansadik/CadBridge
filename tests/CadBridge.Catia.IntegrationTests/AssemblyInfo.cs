using Xunit;

// Every test in this assembly drives the same CATIA session. CATIA is a
// single threaded apartment, so the tests must not run in parallel.
// Without this, one test class can change the active document or close
// a document while another test class reads it.
[assembly: CollectionBehavior(DisableTestParallelization = true)]
