<h1 align="center">
  <br>
  <a href="https://fallen-networks.com/"><img src="https://fallen-networks.com/uploads/monthly_2021_03/1538315463_logolighttheme.png.36c5fd49edcde86bc320fdf5842d9a83.png"></a>
  <br>
  CS2-MovementUnlocker
  <br>
</h1>

<h3 align=center>MovmentUnlockerS2</h3>

<div align=center>
  <a href="https://discord.gg/fallen">
    <img src="https://discordapp.com/api/guilds/261260904656535552/widget.png?style=shield" alt="shield.png">
  </a>
</div>

<p align="center">
  <a href="#about">About</a>
  •
  <a href="#features">Features</a>
  •
  <a href="#setup">Setup</a>
  •
  <a href="#installation">Installation</a>
  •
  <a href="#credits">Credits</a>
  •
  <a href="#courtesies">Courtesies</a>
</p>

## About

<b>MovmentUnlockerS2</b> is a Movement Unlocker plugin ported to SwiftlyS2 from <a href="https://github.com/Source2ZE" target="_blank">Source2ZE's</a> <a href="https://github.com/Source2ZE/MovementUnlocker" target="_blank">MovementUnlocker</a>. Developed using the <a href="https://swiftlys2.net/" target="_blank">Swiftlys2</a> framework; MovmentUnlockerS2 is ported and maintained by "Slime" and "Damien" of the development team of <a href="https://fallen-networks.com/" target="_blank">Fallen-Networks</a>, a gaming community.

## Features

Removes the max speed limitation from players on the ground to feel like CS:S. Needed for movement modes.

## Setup

- Open the repository in whatever .NET IDE you like (e.g., Visual Studio, Visual Studio Code).
- Build the repository and find the output DLL and resources will be placed in the `build/` directory.

## CS2 update compatibility

Version 1.0.1 includes the Linux fix for the 2026-09-22 CS2 update from
[Source2ZE commit 4ea3794](https://github.com/Source2ZE/MovementUnlocker/commit/4ea3794248f961fd0fbdccf893c49f7c7436572d).
The new signature starts with `76 ? F3 0F 51 C0`; the patch changes only the
first byte to `EB`, preserving the existing branch displacement. Update both
`resources/gamedata/signatures.jsonc` and `resources/gamedata/patches.jsonc`
together with the plugin, then restart the server. Windows entries are unchanged.

## Installation

- Install the plugin the way you would typical swiftly plugins.

## Credits

- <a href="https://github.com/Source2ZE" target="_blank">Source2ZE</a> for the metamod plugin [<a href="https://github.com/Source2ZE/MovementUnlocker" target="_blank">Link</a>]

## Courtesies

**ported with 💝 by Fallen-Networks**