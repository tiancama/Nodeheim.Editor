# ADR-0001: A node's position is its center

- Date: 2026-09-11
- Status: accepted

## Decision

The position of a node on the surface is its center. Only the view converts it to the top-left corner.

## Reason

Lines, clicks and drags work with centers. The position is also saved this way, so a change would alter the meaning of existing files.

## Rejected

Top-left corner: every path working with centers had to convert.
