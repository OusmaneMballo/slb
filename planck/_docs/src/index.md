<style>
  .md-header {
    position: initial;
  }
  .md-main__inner {
    margin-top: 0;
  }
  .md-content {
    /* display: none; */
  }
  .md-content__inner {
    padding-top: 0;
  }
  .md-content__inner:before {
    height: 0;
  }

@media screen and (min-width: 60em) {
    .md-sidebar--secondary {
      display: none;
    }
  }

  @media screen and (min-width: 76.25em) {
    .md-sidebar--primary {
      display: none;
    }
  }
</style>

<div class="custom-grid">
  <section class="hero-header">
    <div class="hero-content">
      <h1 class="title is-1">Technical Documentation</h1>
      <p class="subtitle">Browse the latest developer documentation, including tutorials, sample code, articles, and API
        reference.</p>
    </div>
    <div class="hero-header-image-container">
      <img class="hero-header-image" src="assets/rig.png" />
    </div>
  </section>
  <section class="row">
    <div class="column">
      <a href="https://victorious-field-029f42510.2.azurestaticapps.net" target="blanck">
        <div class="card">
          <div class="card-image">
            <img width="50px" src="assets/storybook-icon.svg" alt="Storybook" />
          </div>
          <div class="card-content">
            <div class="card-title subtitle">
              <span>Storybook</span>
            </div>
            <div class="card-description">
              Documentation and Playground for DrillOps UI Components
            </div>
          </div>
        </div>
      </a>
    </div>
    <!-- Governance card -->
    <div class="column">
      <a href="https://kind-pebble-0103e9910.3.azurestaticapps.net/master/Extensibility/governance/index.html">
        <div class="card">
          <div class="card-image">
            <img width="50px" src="assets/drillops-blue-logo.png" alt="Drillops" />
          </div>
          <div class="card-content">
            <div class="card-title subtitle">
              <span>Plugin Governance</span>
            </div>
            <div class="card-description">
              Validation process for 2nd party plugins
            </div>
          </div>
        </div>
      </a>
    </div>
  </section>
  <section class="row">
    <!-- Figma  -->
    <div class="column">
      <a href="https://www.figma.com/file/wsWdhulO8Hz4oQcMbcYq6H/DrillOps-DLS?type=design&node-id=818-2&mode=design&t=agqzeW4omIh2GBfj-0"         target="blanck">
      <div class="card">
        <div class="card-image">
          <img width="50px" src="assets/figma.png" alt="Figma" />
        </div>
        <div class="card-content">
          <div class="card-title">
            <span>Figma</span>
          </div>
          <div class="card-description">
            DrillOps DLS
          </div>
        </div>
      </div>
      </a>
    </div>
    <!-- Jfrog  -->
    <div class="column">
      <a href="https://us2204aartd.jfrog.io/ui/repos/tree/General/choco-dev" target="blanck">
      <div class="card">
        <div class="card-image">
          <img width="50px" src="assets/JFROG.svg" alt="Jfrog" />
        </div>
        <div class="card-content">
          <div class="card-title">
            <span>Jfrog</span>
          </div>
          <div class="card-description">
            Build Artifacts
          </div>
        </div>
      </div>
      </a>
    </div>
  </section>
</div>
