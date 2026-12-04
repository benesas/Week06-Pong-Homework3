# FishyEOS compatibility fix

Upstream: https://github.com/ETdoFresh/FishyEOS

Revision: `1be0b553fb083129a6bcebc7a9ffed8256c186a5`, package 0.0.6.

EOS Plugin: 6.3.1, revision `a8d08da90ca03ec5284b46e5190a1c6ee24a184a`.

The unmodified combination fails compilation because `AuthDataLogin.cs` references `LoginCredentialType.Password`, removed from the new EOS SDK. The one-line compatibility change removes that switch case. The DeviceCode / DeviceidAccessToken flow used by this project is unchanged.

The compatible FishyEOS source is committed under `Assets/FishNet/Plugins/FishyEOS/`, with its upstream license preserved. This makes the fix reproducible without editing Unity's disposable PackageCache. Do not also install the unmodified FishyEOS Git package: it would duplicate the transport and reintroduce the compiler error. The EOS SDK plugin is supplied as a bundled UPM archive from its pinned upstream revision; see EOS_PACKAGE_PROVENANCE.md.

The assembly definition also has an EOS-package version constraint, so importing the asset package into a project without EOS can compile the installer first. Once EOS 6.3.1 is installed, the transport assembly is enabled. This is a packaging change; its runtime implementation is unchanged apart from the removed obsolete switch case.

No paddle, ball or score code was changed to resolve this issue.
