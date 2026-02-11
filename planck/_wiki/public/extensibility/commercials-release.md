# Commercials Release

## Release descriptions

| **State** | **Description** |
|----------|-------------------|
| prerelease | Release is ready for regression tests but these have not yet passed |
| candidate | Release that is passing regression testing either being compliant with the DrillOps QRC or with only a few correctable issues, and that has new features, improvements, and/or corrections that makes sense for a re-deployment. |
| fieldtest | Once candidate release goes through regression testing by QA team, it is considred a "Beta" version and will be made available for limited field deployments (as indicated by field test plans developed by the field test coordinator). |
| GA | Once fieldtest RD has passed the approval from the meeting including Engineering Manager / QA Manager / System Architect / Deployment Manager / Field Test Coordinator / relevant PMs for final release, then it is Generally Accepted (GA) and approved for general field deployment. |
| archived | Release is now archived |

**Note:** Any release can be archived at any time. Once a release is archived, then it cannot be used for deployment.<br/>
**Release transitions:** Candidate -> Fieldtest -> GA

## Releases

<table>
        <tr>
            <th> Name </th>
             <th> Release Date </th>
              <th> Product </th>
              <th> Version </th>
              <th> State </th>
              <th> Config </th>
        </tr>
        <tr>
            <td> drillops-24.4.0.2405290317rc8851227 </td>
            <td> May 29, 2024 </td>
            <td> drillops </td>
            <td> 24.4.0.2405290317rc8851227 </td>
            <td> prerelease </td>
            <td> 34.9.6.dev8849464 </td>
        </tr>
        <tr>
            <td> drillops-24.4.0.2405241811rc8820140 </td>
            <td> May 24, 2024 </td>
            <td> drillops </td>
            <td> 24.4.0.2405241811rc8820140 </td>
            <td> prerelease </td>
            <td> drillops-coda-l-v2-34.9.6.dev8820124 </td>
        </tr>
        <tr>
            <td> drillops-24.4.0.2404301501 </td>
            <td> May 20, 2024 </td>
            <td> drillops </td>
            <td> 24.4.0.2405201502 </td>
            <td> candidate </td>
            <td> drillops-coda-l-v2-34.9.1 | wc-coda-l-v2-34.9.1 </td>
        </tr>
        <tr>
            <td> drillops-23.11.0.2312131101 </td>
            <td> Dec 13, 2023 </td>
            <td> drillops </td>
            <td> 23.11.0.2312131101 </td>
            <td> prerelease </td>
            <td> drillops-coda-l-v2-34.6.3 </td>
        </tr>
        <tr>
            <td> drillops-23.10.0.2311061046 </td>
            <td> Nov 30, 2023 </td>
            <td> drillops </td>
            <td> 23.10.0.2311061046 </td>
            <td> candidate </td>
            <td> drillops-coda-l-v2-33.6.0 </td>
        </tr>
        <tr>
            <td> cbha 23.4.2.2311100057 </td>
            <td> Nov 13, 2023 </td>
            <td> cbha </td>
            <td> 23.4.2.2311100057 </td>
            <td> general </td>
            <td> NA </td>
        </tr>
        <tr>
            <td> drillops-23.4.1.2309061003 </td>
            <td> Sep 20, 2023 </td>
            <td> drillops </td>
            <td> 23.4.1.2309061003 </td>
            <td> fieldtest </td>
            <td> drillops-coda-l-v2-32.5.42 | wc-coda-l-v2-32.5.42 </td>
        </tr>
        <tr>
            <td> drillops-22.10.2.2302281540 </td>
            <td> Mar 15, 2023 </td>
            <td> drillops </td>
            <td> 22.10.2.2302281540 </td>
            <td> general </td>
            <td> drillops-coda-l-v2-30.5.23 | wc-coda-l-v2-30.5.23 </td>
        </tr>
    </table>
