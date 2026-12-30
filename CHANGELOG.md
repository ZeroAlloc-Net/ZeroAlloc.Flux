# Changelog

## [3.0.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/compare/v3.0.0...v3.0.1) (2026-12-30)


### Performance Improvements

* read single-field struct state without a barrier and cache stores in the dispatcher ([#264](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/issues/264)) ([6a5155e](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/6a5155e977c94ad57197e53a218dc4028b2c6f31))

## [3.0.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/compare/v2.0.2...v3.0.0) (2026-12-18)


### ⚠ BREAKING CHANGES

* IDispatcher has a new abstract member. A hand-written IDispatcher must implement DispatchAsync<TAction>(TAction, CancellationToken).

### Features

* take a CancellationToken in IDispatcher.DispatchAsync ([cc0fdc6](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/cc0fdc63b9b0489f3c6e7e145ebf6b58db26283d)), refs [#259](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/issues/259)

## [2.0.2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/compare/v2.0.1...v2.0.2) (2026-12-12)


### Bug Fixes

* **deps:** split .NET runtime packages per target framework ([adb09ca](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/adb09caead664fb3ca862fc74d92099581102e1a))
* **deps:** update dotnet packages to 10.0.16 and 11.0.1 ([bf44d39](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/bf44d3946dd5321db18928e8a5197ab4aeff7e7d))

## [2.0.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/compare/v2.0.0...v2.0.1) (2026-11-22)


### Bug Fixes

* build the generator against Roslyn 5.0 so every .NET 10 SDK loads it ([#244](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/issues/244)) ([35035b5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/35035b5a45e762b1967a968b90feaf75d6357a25))

## [2.0.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/compare/v1.4.1...v2.0.0) (2026-11-21)


### ⚠ BREAKING CHANGES

* ZeroAlloc.Flux and ZeroAlloc.Flux.Blazor no longer ship net8.0 assets, so consumers must target net10.0 or later. See the Behaviour change section of the PR for migration steps.

### Features

* target net10.0 and net11.0, drop net8.0 ([087f195](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/087f195830261740e48c86e3531ea2c49118cca2))

## [1.4.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/compare/v1.4.0...v1.4.1) (2026-11-16)


### Bug Fixes

* embed PDBs so Go to Definition shows the package source ([#233](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/issues/233)) ([1d4ff4e](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/1d4ff4e52c524b21f38a81b66d1355c360f5b764))

## [1.4.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/compare/v1.3.0...v1.4.0) (2026-11-11)


### Features

* add net11.0 target ([#212](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/issues/212)) ([b477bb1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/b477bb18f69479a2f6e454bbf0fdd31ecea69ec5))


### Documentation

* add context7.json to claim the library on Context7 ([#214](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/issues/214)) ([774c541](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/774c541c447ad2c9b4940b97321ddeb0a8d80c7a))

## [1.3.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/compare/v1.2.2...v1.3.0) (2026-10-28)


### Features

* add protected virtual Dispose hook to FluxComponent ([#193](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/issues/193)) ([14cafdf](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/14cafdf5e31b1fff0a67e1e55558986bcc304278))


### Bug Fixes

* always emit AddZeroAllocFlux and FluxDispatcher ([#192](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/issues/192)) ([fc91be9](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/fc91be9ffb7b7c73bda96542750da380ded6e77d))
* stop a feature-less host from shadowing a referenced AddZeroAllocFlux ([#196](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/issues/196)) ([fe79866](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/fe798661d0bff6bb9dacb550bd1fc2ca5945715e)), closes [#190](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/issues/190)

## [1.2.2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/compare/v1.2.1...v1.2.2) (2026-10-16)


### Documentation

* link the live flux.zeroalloc.net docs site ([#171](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/issues/171)) ([15e0dfb](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/15e0dfb1a160325254224cde656852ef150040fd))

## [1.2.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/compare/v1.2.0...v1.2.1) (2026-10-16)


### Documentation

* rewrite the readme as a product page ([#167](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/issues/167)) ([e79e3e6](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/e79e3e6e933d63de2596545093e6cf7f048f936d))

## [1.2.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/compare/v1.1.11...v1.2.0) (2026-10-15)


### Features

* report reducer and feature contracts the generated code cannot meet ([#164](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/issues/164)) ([d79ea1f](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/d79ea1f8d58a01917914ad9c39b2b59608087cbb)), closes [#163](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/issues/163)


### Documentation

* add the user guide for the zeroalloc.net docs site ([#162](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/issues/162)) ([edad1a0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/edad1a0d9162d9359e6752d63e1682134a5bb3d2))
* remove the placeholder and correct the dispatch description in the README ([#160](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/issues/160)) ([e0d9275](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/e0d927502f52371c66dbcf7fac8bc3a17539d4de))

## [1.1.11](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/compare/v1.1.10...v1.1.11) (2026-10-12)


### Bug Fixes

* **blazor:** reference components so the package builds for blazor webassembly ([#156](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/issues/156)) ([e545d66](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/e545d663d647d84ed988573f53688d4d205890fa))

## [1.1.10](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/compare/v1.1.9...v1.1.10) (2026-10-12)


### Code Refactoring

* remove NetFabric.Hyperlinq.Analyzer ([#154](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/issues/154)) ([8992027](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/8992027eb299ac200131ae5967cd39510145ced6))

## [1.1.9](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/compare/v1.1.8...v1.1.9) (2026-10-11)


### Performance Improvements

* cache the StateHasChanged delegate in FluxComponent ([#151](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/issues/151)) ([778ca36](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/778ca36c4f8fbbc0a4157fb6e799f0c50c401e72)), closes [#150](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/issues/150)

## [1.1.8](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/compare/v1.1.7...v1.1.8) (2026-09-30)


### Bug Fixes

* give every generated store a unique class name, and reject features no store can serve ([#144](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/issues/144)) ([03b0f3c](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/03b0f3ccaf91efbd5d9260e9071628411e34d889)), closes [#142](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/issues/142)
* name store files after the feature's namespace, containing types and arity ([#143](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/issues/143)) ([d3c1fa0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/d3c1fa0bcade73ca1f2d70966a35aac7476ef6dc)), closes [#141](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/issues/141)
* read struct feature state through a sequence lock so Value is never torn ([#139](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/issues/139)) ([0f2b5bf](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/0f2b5bf330695c3acc817b6c1c3fe2e103158735)), closes [#134](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/issues/134)

## [1.1.7](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/compare/v1.1.6...v1.1.7) (2026-09-30)


### Bug Fixes

* give each store local in the dispatcher fan-out a unique name so the generated code compiles ([ac1f0fe](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/ac1f0fe7c940b47c88ff0130cb1d293831625c39))


### Performance Improvements

* make the generator's pipeline models value data so unrelated edits hit the cache ([ac1f0fe](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/ac1f0fe7c940b47c88ff0130cb1d293831625c39))

## [1.1.6](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/compare/v1.1.5...v1.1.6) (2026-09-30)


### Bug Fixes

* run reducers inside the store's atomic section so concurrent dispatches keep every update ([#135](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/issues/135)) ([4044a6d](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/4044a6d1aa3087529462c5602ece7b99f178e60c))

## [1.1.5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/compare/v1.1.4...v1.1.5) (2026-09-28)


### Bug Fixes

* mark released analyzer rules and public api as shipped and automate the move ([#128](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/issues/128)) ([6520b86](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/6520b86c1e60324343b5f1fa7676e72ec3b30efe))
* report ZFLUX001, ZFLUX002 and ZFLUX004 at the parameter, reducer or argument they are about ([0cddbf9](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/0cddbf97ae35678701f99965ec2face7e77d3b6d))
* report ZFLUX003 for a reducer with fewer than two parameters instead of skipping it ([0cddbf9](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/0cddbf97ae35678701f99965ec2face7e77d3b6d))


### Tests

* cover value types in the AOT smoke ([#130](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/issues/130)) ([342bcc4](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/342bcc42144ce478ad24b2ecdfdbd060560298ba))

## [1.1.4](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/compare/v1.1.3...v1.1.4) (2026-09-20)


### Bug Fixes

* **ci:** pin the SDK floor at the .NET 10 GA band, not the newest patch ([#113](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/issues/113)) ([b70ae90](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/b70ae90dbbb22374d0b23490197bd79f007697ee))

## [1.1.3](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/compare/v1.1.2...v1.1.3) (2026-09-20)


### Bug Fixes

* correct the rescue workflow comment after the component collapse ([#111](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/issues/111)) ([d98fb1e](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/d98fb1e62a89fa00f554e48674d7e76c63c384eb))

## [1.1.2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/compare/v1.1.1...v1.1.2) (2026-09-20)


### Bug Fixes

* **ci:** gate publish on the multi-component release outputs ([#95](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/issues/95)) ([3060720](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/3060720cf46984eebc3d4b63fe0c4d04d3dfc1ef))
* **ci:** stamp the assembly version when publishing from a manifest ([#104](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/issues/104)) ([9155125](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/9155125ccff81b128abb06b07b4d5bc517662e15))
* point the release manifest at the last version that shipped ([#109](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/issues/109)) ([947a230](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/947a230ca2d5bf748f24d25fe888cfc410509346))
* release every package at one version ([#108](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/issues/108)) ([da1d557](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/da1d5577c1778d720ce36a4ad441d711007af8b7))
* turn warnings into errors, fixing the six findings that were real ([#29](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/issues/29)) ([36de449](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/36de449ed6817b421a5ffbfdc72afdf87f2636be))

## [1.2.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/compare/v1.1.1...v1.2.0) (2026-09-14)


### Features

* **blazor:** add AddZeroAllocFluxBlazor DI extension stub ([0dd62ab](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/0dd62ab9047ca105d4d01f63ab474ecea9e2f149))
* **blazor:** add FluxComponent base class ([06787ee](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/06787ee509662bdaa1828a304763efa527f22e72))
* **core:** add [Feature] attribute ([d988f63](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/d988f637f519e9e87c39762cafee095e22ae420f))
* **core:** add [Reducer] attribute ([26137f1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/26137f16ab5325f837beecab9bc629a304900e3d))
* **core:** add IDispatcher interface ([77a6166](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/77a61663ab71b5723607c01b208d34a370deea7c))
* **core:** add IStore&lt;TState&gt; interface ([dc52874](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/dc52874a5ddc629dab30e5e1ee6c1c79a84c5d8f))
* **generator:** declare ZFLUX001-ZFLUX005 diagnostic descriptors ([6257090](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/62570904f0dd1bba066d8da596abb117dab14a12))
* **generator:** discover [Feature]-decorated types via ForAttributeWithMetadataName ([7ba587b](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/7ba587b7bd7cb12bda62b6f25b5f045859372e11))
* **generator:** discover [Reducer] methods + validate signatures ([5f045c8](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/5f045c85206fded077ec118fe9c841f8e1c5a720))
* **generator:** emit AddZeroAllocFlux DI extension ([2052815](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/205281555be0091e2bebd0ae31cae32c55eafe28))
* **generator:** emit IDispatcher implementation with fan-out ([1a9b6c2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/1a9b6c22fe705b608c8f1355a3b82ee619d99c0b))
* **generator:** emit per-feature Store&lt;TState&gt; implementations ([62523a8](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/62523a8e88be559fe76d253187cbdd917afd75fe))
* **generator:** validate [Feature(InitialState=...)] factory signature ([49d74c8](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/49d74c8bfc3031617f12c69fa6c2208958fc8d84))
* **generator:** wire IIncrementalGenerator entry point ([a717bca](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/a717bca7e7a2d055f4506ea40b1ce532b1723583))
* **sample:** console end-to-end demo ([a3977bc](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/a3977bc094657f757d217b0553d9b145f6d91243))


### Bug Fixes

* **build:** drop PackageIcon reference until Flux-themed icon ships ([a1de004](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/a1de004cb494d474d66f83395fb606929ac726f4))
* **ci:** add gitversion tool manifest + remove generator pack steps ([f475ded](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/f475ded7e4fd8107ea4adef92d452f9ffe26d454))
* **tests:** pin the generator fixtures' reference set, unblocking Test.Sdk 18 ([#25](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/issues/25)) ([0320346](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/03203463fa317f920e42dbdc62c333972d690ade))
* turn warnings into errors, fixing the six findings that were real ([#29](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/issues/29)) ([36de449](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/36de449ed6817b421a5ffbfdc72afdf87f2636be))


### Documentation

* add README with quick-start + badges ([0a1a680](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/0a1a680add9612925cf7590ce6876fd3f24b73f5))
* initial design for ZeroAlloc.Flux v1.0.0 ([04c67cb](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/04c67cbdde87ce325a2a1b3e6b6d8bd2a546a591))
* **plans:** implementation plan for ZeroAlloc.Flux v1.0.0 ([d7003cb](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/d7003cb7049904a566f1f9bb9bcab140b184844e))


### Tests

* **alloc:** assert 0 B budgets on DispatchAsync sync path + Value getter ([847dfc2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/847dfc26f0bed0b037d51014335d44afa18d41a9))
* **aot:** smoke binary exercises one feature end-to-end under PublishAot=true ([c51b8cc](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/c51b8ccbf3be2aa07cd73933ef13ab7d874fd2ec))
* **blazor:** FluxComponent re-renders on store update via bunit ([b19f81d](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/b19f81d5571d2c1a355296ac931051634756c9ab))
* **blazor:** FluxComponent unsubscribes on Dispose ([5a12c54](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/5a12c54f48d43b8941a783645e98fc2d4e5357f9))
* **generator:** add TestHarness for VerifyXunit snapshot tests ([a13edb3](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/a13edb39290b965e7b86d12b5bf6f513640de420))
* **generator:** assert clean source emits no ZFLUX diagnostics ([bb8a1c2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/bb8a1c2be05ec3f95d792dc3c9c9e78e4684bdde))
* **runtime:** assert class-state feature updates via CAS path ([b06ff55](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/b06ff555e56df3708f3aa803c97ad3ef9d249f35))
* **runtime:** assert DispatchAsync fan-out across matching features ([1ce2e8e](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/1ce2e8e722402dcebbb2197ca04c460127850df9))
* **runtime:** assert StateChanged fires exactly once per dispatch ([0d5976d](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/0d5976d1a79dd888cdd496ee69cad515f5121d78))
* **runtime:** wire DispatchAsync&lt;TAction&gt; route to concrete overloads ([7a2f96d](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/7a2f96d200b36ab8bb76c7ee4c5cff04a6dba1c1))

## [1.1.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/compare/v1.1.0...v1.1.1) (2026-08-09)


### Bug Fixes

* **tests:** pin the generator fixtures' reference set, unblocking Test.Sdk 18 ([#25](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/issues/25)) ([0320346](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/03203463fa317f920e42dbdc62c333972d690ade))

## [1.1.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/compare/v1.0.0...v1.1.0) (2026-05-26)


### Features

* **sample:** console end-to-end demo ([a3977bc](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/a3977bc094657f757d217b0553d9b145f6d91243))


### Tests

* **aot:** smoke binary exercises one feature end-to-end under PublishAot=true ([c51b8cc](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/c51b8ccbf3be2aa07cd73933ef13ab7d874fd2ec))

## 1.0.0 (2026-05-26)


### Features

* **blazor:** add AddZeroAllocFluxBlazor DI extension stub ([0dd62ab](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/0dd62ab9047ca105d4d01f63ab474ecea9e2f149))
* **blazor:** add FluxComponent base class ([06787ee](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/06787ee509662bdaa1828a304763efa527f22e72))
* **core:** add [Feature] attribute ([d988f63](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/d988f637f519e9e87c39762cafee095e22ae420f))
* **core:** add [Reducer] attribute ([26137f1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/26137f16ab5325f837beecab9bc629a304900e3d))
* **core:** add IDispatcher interface ([77a6166](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/77a61663ab71b5723607c01b208d34a370deea7c))
* **core:** add IStore&lt;TState&gt; interface ([dc52874](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/dc52874a5ddc629dab30e5e1ee6c1c79a84c5d8f))
* **generator:** declare ZFLUX001-ZFLUX005 diagnostic descriptors ([6257090](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/62570904f0dd1bba066d8da596abb117dab14a12))
* **generator:** discover [Feature]-decorated types via ForAttributeWithMetadataName ([7ba587b](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/7ba587b7bd7cb12bda62b6f25b5f045859372e11))
* **generator:** discover [Reducer] methods + validate signatures ([5f045c8](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/5f045c85206fded077ec118fe9c841f8e1c5a720))
* **generator:** emit AddZeroAllocFlux DI extension ([2052815](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/205281555be0091e2bebd0ae31cae32c55eafe28))
* **generator:** emit IDispatcher implementation with fan-out ([1a9b6c2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/1a9b6c22fe705b608c8f1355a3b82ee619d99c0b))
* **generator:** emit per-feature Store&lt;TState&gt; implementations ([62523a8](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/62523a8e88be559fe76d253187cbdd917afd75fe))
* **generator:** validate [Feature(InitialState=...)] factory signature ([49d74c8](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/49d74c8bfc3031617f12c69fa6c2208958fc8d84))
* **generator:** wire IIncrementalGenerator entry point ([a717bca](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/a717bca7e7a2d055f4506ea40b1ce532b1723583))


### Bug Fixes

* **build:** drop PackageIcon reference until Flux-themed icon ships ([a1de004](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/a1de004cb494d474d66f83395fb606929ac726f4))
* **ci:** add gitversion tool manifest + remove generator pack steps ([f475ded](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/f475ded7e4fd8107ea4adef92d452f9ffe26d454))


### Documentation

* add README with quick-start + badges ([0a1a680](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/0a1a680add9612925cf7590ce6876fd3f24b73f5))
* initial design for ZeroAlloc.Flux v1.0.0 ([04c67cb](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/04c67cbdde87ce325a2a1b3e6b6d8bd2a546a591))
* **plans:** implementation plan for ZeroAlloc.Flux v1.0.0 ([d7003cb](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/d7003cb7049904a566f1f9bb9bcab140b184844e))


### Tests

* **alloc:** assert 0 B budgets on DispatchAsync sync path + Value getter ([847dfc2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/847dfc26f0bed0b037d51014335d44afa18d41a9))
* **blazor:** FluxComponent re-renders on store update via bunit ([b19f81d](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/b19f81d5571d2c1a355296ac931051634756c9ab))
* **blazor:** FluxComponent unsubscribes on Dispose ([5a12c54](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/5a12c54f48d43b8941a783645e98fc2d4e5357f9))
* **generator:** add TestHarness for VerifyXunit snapshot tests ([a13edb3](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/a13edb39290b965e7b86d12b5bf6f513640de420))
* **generator:** assert clean source emits no ZFLUX diagnostics ([bb8a1c2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/bb8a1c2be05ec3f95d792dc3c9c9e78e4684bdde))
* **runtime:** assert class-state feature updates via CAS path ([b06ff55](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/b06ff555e56df3708f3aa803c97ad3ef9d249f35))
* **runtime:** assert DispatchAsync fan-out across matching features ([1ce2e8e](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/1ce2e8e722402dcebbb2197ca04c460127850df9))
* **runtime:** assert StateChanged fires exactly once per dispatch ([0d5976d](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/0d5976d1a79dd888cdd496ee69cad515f5121d78))
* **runtime:** wire DispatchAsync&lt;TAction&gt; route to concrete overloads ([7a2f96d](https://github.com/ZeroAlloc-Net/ZeroAlloc.Flux/commit/7a2f96d200b36ab8bb76c7ee4c5cff04a6dba1c1))
