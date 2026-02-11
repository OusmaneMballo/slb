# Planck Developer Wiki

| build | status |
|-------|:--------:|
|Heisenberg|[![Build Status](https://dev.azure.com/slb1-swt/Planck/_apis/build/status/Planck/Heisenberg-Pipeline-CI)](https://dev.azure.com/slb1-swt/Planck/_build/latest?definitionId=6076)|
|DrillOps|[![Build Status](https://dev.azure.com/slb1-swt/Planck/_apis/build/status/Planck/DrillOps-Pipeline-CI)](https://dev.azure.com/slb1-swt/Planck/_build/latest?definitionId=5652)|

## About

This wiki is intended for any information linked to the Planck Project with a focus on Code, Architecture and Design. It lives alongside, is versioned and branched with the code.

Avoid including content that already exists and is better tracked elsewhere, like requirements, user stories, bugs / defects.

Binary content (like vsdx, ppt, doc, pdf, ...) _may_ be included, but be wary of file size, and consider hosting elsewhere (e.g. sharepoint) if possible.

Do include:

- technical review content
- architectural / design decisions [[ADRs](https://github.com/joelparkerhenderson/architecture_decision_record)]
- how to / instructional information related to software development & operations
- coding / architectural guidelines
- anything that adds clarity and understanding to the code / development process

## Contributing

This wiki is published from from the [_wiki](https://slb1-swt.visualstudio.com/_git/planck?path=%2F_wiki&version=GBmaster) folder within the [Planck](https://slb1-swt.visualstudio.com/_git/planck) git repository.

All content is in [Markdown](https://docs.microsoft.com/en-us/vsts/project/wiki/markdown-guidance?view=vsts), and is commited into the repository via pull requests just like any code changes.

Presently, the `_wiki` folder has been excluded from triggering any builds, but tests to verify content, detect dead links & references, etc. may be added in future.

Much of the initial content has been migrated over from the [Planck Platform Wiki](https://wiki.slb.com/display/planckwiki) and the source content [archived here](https://wiki.slb.com/pages/viewpage.action?pageId=121376659).

## Links

- [VSTS READMEs & Wikis](https://docs.microsoft.com/en-us/vsts/project/wiki/?toc=/vsts/project/wiki/toc.json&bc=/vsts/project/wiki/breadcrumb/toc.json&view=vsts)
- [Markdown Guidance](https://docs.microsoft.com/en-us/vsts/project/wiki/markdown-guidance?view=vsts)
- [Planck Architecture Slides](https://slb001.sharepoint.com/sites/planck/Shared%20Documents/Architecture%20and%20Design/Planck%20Architecture.pptx?web=1)
- [Weekly Architects Review](https://slb001.sharepoint.com/sites/planck/Shared%20Documents/Architecture%20and%20Design/Weekly%20Architect%20reviews)
- [DrillOps Pipeline Build](https://dev.azure.com/slb1-swt/Planck/Planck%20Team/_build?definitionId=5652&_a=summary)
- [MonoRepo Build](https://dev.azure.com/slb1-swt/Planck/_build?definitionId=5782&_a=summary)
- [Planck Dashboard](https://dev.azure.com/slb1-swt/Planck/_dashboards/Planck%20Team/6c11d8ab-9442-4b7d-8c45-add86dec0b8b)
- [Original Planck Wiki](https://wiki.slb.com/display/planckwiki/Planck+Platform+Wiki+Home)
- [Heisenberg FAQ](https://slb1-swt.visualstudio.com/heisenberg-faq/_wiki/wikis/heisenberg-faq.wiki?wikiVersion=GBwikiMaster&pagePath=%2FHeisenberg%20FAQ)
- [Branches - DrillOps Release Definition Repository](https://dev.azure.com/slb1-swt/Planck/_git/release-definition-drillops/branches?_a=mine)
- [Branches - Heisenberg Release Definition Repository](https://dev.azure.com/slb1-swt/Planck/_git/release-definition-heisenberg/branches?_a=mine)
- [Branches - Planck Repository](https://dev.azure.com/slb1-swt/Planck/_git/planck/branches?_a=mine)
- [SonarQube](https://metrics.planck.swt.slb.com)
