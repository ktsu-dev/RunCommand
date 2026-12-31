## v1.9.7 (patch)

Changes since v1.9.6:

- Settle the spin test on one quiet run, not on every run being quiet (Claude)
- Wait for a running output action before a cancelled or failed run throws [patch] (Claude)
- Move the quiet-after-exit stop into its own method (Claude)
- Filter the failed reads with Where (Claude)
- Return once the command exits even if a background child holds the output pipes [patch] (Claude)
- ci: call the shared Update SDKs workflow instead of the inline script (#157) (matt-edmondson)

