[//]: <> (Note: This is a comment that doesn't outputted in the html rendering)
[//]: <> (Title should be short present tense imperative phrase less than 50 characters, like a git commit message.)

# Integration with DrillOps

[//]: <> (date of creation)
Date: 2024-xx-xx

**Status**: accepted

## Context

RheoProfiler was designed to ship with Agora box. However, the Agora team was not able to qualify its solution in different countries. There was no SRE support by the Agora team. The deployment proved difficult and the solution was not scalable. The team decided to integrate with DrillOps, a edge based solution that is already deployed in multiple countries. The strategy to converge most edge solutions to DrillOps was already in place.

## Decision

The decision has been made in early 2024 to integrate RheoProfiler with DrillOps. The integration will start with a POC using a lab setup in the office in 2024.
A method of communication between RheoProfiler and DrillOps will be later defined.

## Consequences

The integration will allow RheoProfiler to be deployed in all countries where DrillOps is already deployed. It will also reduce he footprint for rigs where DrillOps Rig is already present. By adopting the standard REIS hardware, there will be less qualifications and certifications required by the RheoProfiler team, which will just focus on the RheoProfiler machine and any subsequent plugin that will be developed.

However it might result in a loss of flexibility for the RheoProfiler team, as they will have to follow the DrillOps release cycle. it might also require more resources to identify and fix any gaps when using DrillOps versus an already working solution.

## Alternatives Considered

Keep using Agora box.

## References
