# Introduction 

This folder is dedicated to capture ADRs (Architecture Decision Records) for the cement health data acquisition and publishing to the Equipment Historian, within DrillOps and any subsequent Plugin modules developed to address this requirement.

It will be following the [LADR][1] technique.

Each ADR is kept in a separate .md file located in the `adr` folder.

ADR files are named using the following naming convention : `nnnn-short-description.md` where:
1. `nnnn` is a sequential number
2. `short-description` is a short description of the ADR with no white spaces

ADR files are never deleted. If a decision is revised a new ADR file is created capturing the new decision and the old ADR file is edited to change the status to deprecated.

This ADR was created based on the [DELFI ADR](https://slb-swt.visualstudio.com/delfi-architecture/_wiki/wikis/DELFI%20Architecture%20Decision%20Records/8/home-page)

# Contribute
To create a new AD:
1.	Clone this repo
2.	Create a new branch
3.	Create a new ADR file in the `adr` folder by copying the template.md file located in this and following the naming convention described above.
4.	Commit and push your changes
5.  Submit a pull request.

PS: In [Visual Studio Code][2], it is recommended to use [Code Spell Checker][3] to check spelling.

# Reference
- [LADR][1]
- [Visual Studio Code][2]
- [Code Spell Checker][3]

[1]: https://www.thoughtworks.com/radar/techniques/lightweight-architecture-decision-records
[2]: https://github.com/Microsoft/vscode
[3]: https://marketplace.visualstudio.com/items?itemName=streetsidesoftware.code-spell-checker