# Pooling: before and after

Test: `EffectPool` with "Test Burst" ticked makes 300 puffs every second.
The time and the memory of every burst are written to the Console.
Unity 6000.3.24f1, Editor, Level1, Dec 11 2026.

| Version | Time for 300 puffs | Managed memory change |
|---|---|---|
| Before (Use Pool off, Instantiate and Destroy) | about 2.05 - 2.10 ms | 0 - 48 KB per burst |
| After (Use Pool on, objects are reused) | about 0.52 - 0.56 ms | 0 KB |

The burst is about 4 times faster with the pool and it makes no garbage.
These are Editor numbers, so a phone will be different. The Profiler screenshots are added separately.

## Profiler screenshots

- docs/profiler_before_no_pool.jpg - Use Pool OFF, burst frame: PlayerLoop GC Alloc 13.0 KB, 1.59 ms (normal frames: 262 B, about 0.75 ms).
- docs/profiler_after_pool.jpg - Use Pool ON, a normal frame during the test: EffectPool.Update 0 B GC Alloc. With the pool the burst does not show as a spike any more.
