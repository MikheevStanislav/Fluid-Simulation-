# Particle / Molecule Simulation in Unity

A small Unity project for simulating 2D particles (molecules) inside a bounding box.

The project contains:
- particle generation,
- simple gravity,
- collision with box boundaries,
- density calculation via smoothing kernel,
- an experimental basis for pressure / fluid-like behavior.

At the moment, the project looks like a mix of two implementations:
1. an older **molecule-based** version,
2. a newer **GameManager + Particles** version.

The main active logic is built around:

- `GameManager`
- `ParticlesGenerator`
- `ParticlesPhysic`
- `Math`

---

## Features

- Spawn multiple circular particles in a 2D scene
- Store particle positions globally
- Apply gravity every frame
- Handle collisions with the simulation box
- Recalculate particle densities using a smoothing kernel
- Draw / define a simulation area
- Prepare groundwork for pressure-based particle interaction

---

## Project Structure

### `GameManager.cs`
Central manager for global simulation settings and shared arrays.

Stores:
- number of particles
- particle radius
- particle mass
- smoothing radius
- gravity
- bounding box size
- energy loss on collision
- target density
- pressure multiplier
- particle objects
- particle positions
- densities

It also implements a singleton pattern through:

```csharp
public static GameManager Instance;
