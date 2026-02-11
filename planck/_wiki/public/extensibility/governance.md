# Plugin governance

The validation process for new 2nd party plugins can be summarized as follow:

![Plugin process](./attachments/process-new-plugin.png)

![Teams](./attachments/process-teams.png)

Management of 2nd party plugins when new DrillOps version is released:

![New RD](./attachments/process-new-rd.png)

# Detailed process and deliverables

## Plugin proposal

![proposal](./attachments/process-proposal.png)

| Step | Actor/trigger |  Activities | Approval |
|---|---|---|---|
| **Plugin proposal** | Plugin team PM | Provide to Extensibility team:<br>High level summary of plugin-project as a wiki page, including:<br>- Goal of project / drivers / big picture<br>- Basic plugin info (name etc…)<br>- Planned timeline<br>- Deployment goals (field test, short term deployment, long term deployment), targeted DrillOps RD (Connect BHA vs DrillOps)<br>- Team members (at least Project Manager, Product Champion and Application Owner)<br>- High level architecture diagram, foreseen dependencies (including 3rd party libraries etc…)<br>- High level test strategy<br>- Sustaining strategy |  |
| **Accepted?<br>(business/<br>organization vision)** | DrillOps team<br>(business/org) | Decide if valid plugin project:<br>- Overall validity (does the function exists already, is DrillOps the right framework etc…)<br>- Compatibility with DrillOps product strategy<br>- Feasibility (example: can Extensibility team provide required support, does plugin bring any need of work for another team (core team, other DrillOps project, other plugin etc…)) | Scaled approval process(*)<br>Involving potentially:<br>- DrillOps program manager<BR>- DrillOps product owner<br>- DrillOps extensibility manager<br>- DrillOps QA manager<br>- Other SME |
| **Accepted?<br>(technical vision)** | DrillOps team<br>(technical) | Decide if valid plugin project:<br>- compatible with architecture vision<br>- compatible with security constraints  | Scaled approval process(*)<br>Involving potentially:<br>- DrillOps project architect<br>- Core architect<br>- Rig architect<br>- System architect<br>- Cybersecurity architect<br>- Other SME |

## Kick off and development

![kickoff](./attachments/process-kickoff.png)

| Step | Actor/trigger |  Activities | Approval |
|---|---|---|---|
| **Kickoff** | Plugin team PM | Organize SBG type kickoff meeting (using SLM template for agenda / participants)  | As per SBG |
| | Plugin team PM | If project approved, create a DPM record for project.<br> See [here](./governance/plugin-dpm.md) for details  |  |
| **Plugin development<br>testing** | Plugin team PM | Activities fully driven by plugin team:<br>- Creation of DevOps work items [optional]<br>- Development/Testing activities<br>- Monthly meeting with Extensibility team<br>- Tech reviews can be triggered on demand (point of contact is Extensibility team)<br>- Work/Documentation needed to obtain DLO compliance [note: some aspects of DLO compliance can be obtained by referring to DLO compliance of the hosting platform (DrillOps rig)] | |

## Store candidate

![candidate](./attachments/process-candidate.png)

| Step | Actor/trigger |  Activities | Approval |
|---|---|---|---|
| **Submit store canditate** | Plugin team | Provide:<br>- Links to DevOps (closed) requirements [if applicable].<br>- SonarQube quality goals reached<br>- Summary of test plan + results<br>- mySLM compliance ("all green" on mySLM dashboard) and/or DLO compliance<br>- Detailed `readme.md` page for each plugin<br><br>If for production use:<br>- Basic verification procedure for DrillOps QA sanity test<br> | |
| **Accepted?** | Extensibility team<br>+<br>rig architect<br>+<br>QA| Verify submitted package:<br>- Plugin size <  defined size (TBD)<br>- Validity of entitlements (consumed APIs, target platform, ports)<br>- Dependency Scans: Verify that the api libraries / interfaces in the package & manifest are matching the target RD<br>- Test minimum workflow (install + plugin sanity check)<br>- Runtime validation (test environment). Check for memory, CPU, open files, open ports, API calls… | Approval:<br>DrillOps rig architect<br>DrillOps QA manager<br>related DrillOps project manager (if any)<br><br>Informed:<br>DrillOps program manager<br>DrillOps product owner<br>DrillOps extensibility manager |
| **Make available in store** | DrillOps QA manager<br>or<br>DrillOps rig architect | Publish the plugin in the production store | |

## Continuing development and/or Sustaining

![continuing](./attachments/process-sustaining.png)

| Step | Actor/trigger |  Activities | Approval |
|---|---|---|---|
| **Update Needed ?** | Plugin team | The plugin team takes care of bug fixes and evolutions needed to be done to the plugin.<br>Once a new version is ready to be deployed, the "Store candidate" process has to be followed (see above) | |