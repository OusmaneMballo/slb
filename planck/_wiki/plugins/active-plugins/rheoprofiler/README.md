# Introduction

This project was created for WEC Drilling Fluids, initially on the RP200 series of RheoProfilers. It has evolved to encompass other parts of the system like PnP (aka RP DS) and more capable systems like RP300 (continuous rheology, pressurized density) The code in this repository tackles the C# services and containers used in RheoProfilers, mainly hosted today on the Agora Gateway, aka Delfi Edge Gateway.

A decision to integrate with DrillOps was made in early 2024.

This wiki page is dedicated to capture ADRs (Architecture Decision Records) for the RheoProfiler integration with DrillOps, architecture diagrams, design decisions and requirements.

If plugins are developed in DrillOps Rig for Well Construction Drilling Fluids, the steps to get started, test and deploy will be documents in the respective plugin folder README.md, not in this wiki.

## ADRs

All decisions will be recorded in the [adr](./architecture/adr/README.md) folder.

## Architecture

The architecture of the RheoProfiler is described in the [architecture](./architecture/README.md) folder.

## Design Decisions

The design decisions of the RheoProfiler is described in the [design](./design/README.md) folder.

## Requirements

The requirements of the RheoProfiler is described in the [requirements](./requirements/README.md) folder.
