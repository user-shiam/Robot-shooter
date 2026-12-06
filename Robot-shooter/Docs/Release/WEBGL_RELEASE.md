# Building and hosting Robot Shooter

Play: https://user-shiam.github.io/Robot-shooter/

## Local build

1. Install Unity 6000.6.0f1 and its Web Build Support module.
2. Open the inner Robot-shooter project and let Unity restore its packages.
3. Open Assets/Endless/Endless.unity.
4. Outside Play mode, choose Robot Shooter → Build WebGL Review. The command-line entry point is EndlessBuild.WebGL.
5. A successful build has zero errors and contains index.html plus the Build and TemplateData folders under Builds/WebGL.
6. Double-click Open Game.cmd to serve the game locally on Windows. The launcher can also serve the prebuilt docs folder from a fresh checkout. Click LOAD GAME, then PLAY LEVEL 1.

The build uses WebGL 2, gzip compression with decompression fallback, hashed filenames, and a responsive template. It needs HTTP hosting rather than opening index.html directly from the file system.

## GitHub Pages

The public site uses the webgl branch and its /docs folder. The docs/.nojekyll file keeps the Unity build files intact. The website's loading image is stored as a regular Git file, so hosting does not require downloading source artwork through Git LFS.

To update the game, validate a new build, copy index.html, Build, TemplateData and any StreamingAssets into the repository's docs folder, then commit and push to webgl. Preserve .nojekyll and update the SHA-256 manifest when the output changes. Check the Pages deployment and the actual game after the upload.

Verify loading, movement, jumping, firing, simultaneous touch inputs, pause/resume, death/retry, sound, saved progress, resizing and fullscreen. Keep a known working build for rollback. Physical Android and iOS checks should be run before claiming full mobile coverage.

Public hosting was requested on 6 December 2026. Asset-permission documentation is still incomplete; see ASSET_PROVENANCE.md. Hosting approval does not establish third-party artwork or music rights.

An optional deployment workflow template is included as deploy-webgl.yml. The current site uses GitHub's branch-based deployment and does not require that template to be installed as a workflow.