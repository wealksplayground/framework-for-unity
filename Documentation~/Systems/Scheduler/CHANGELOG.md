# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

---

## [1.0.0] - 2026-12-31

### Added

- `Scheduler` class — key-based manager driving timer tasks from an external `Update` loop.
- `TryAddTask` — registers a task by unique key with a positive duration and a completion callback.
- `TryPauseTask` / `TryResumeTask` — suspend and resume time accumulation on an active task without removing it.
- `TryRemoveTask` — cancels a task early without firing its callback.
- `Update(float deltaTime)` — advances all active tasks, auto-removes completed ones, and fires their callbacks after the iteration.
- `ScheduleTask` — internal timer accumulating elapsed time until it reaches its duration.
