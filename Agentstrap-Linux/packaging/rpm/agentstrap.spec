Name:           agentstrap
Version:        0.1.0
Release:        1%{?dist}
Summary:        Roblox experience and customization manager
License:        MIT
BuildArch:      x86_64
Requires:       glibc
Requires:       libX11
Requires:       libICE
Requires:       libSM
Requires:       fontconfig
Requires:       libGL

%description
Agentstrap desktop utility for managing a local Roblox experience library and launch configuration.

%install
mkdir -p %{buildroot}/usr/lib/agentstrap %{buildroot}/usr/bin %{buildroot}/usr/share/applications %{buildroot}/usr/share/icons/hicolor/256x256/apps
cp -a %{_sourcedir}/publish/linux-x64/. %{buildroot}/usr/lib/agentstrap/
printf '#!/bin/sh\nexec /usr/lib/agentstrap/Agentstrap "$@"\n' > %{buildroot}/usr/bin/agentstrap
chmod 755 %{buildroot}/usr/bin/agentstrap
install -m644 %{_sourcedir}/agentstrap.desktop %{buildroot}/usr/share/applications/agentstrap.desktop
install -m644 %{_sourcedir}/agentstrap.png %{buildroot}/usr/share/icons/hicolor/256x256/apps/agentstrap-linux.png

%files
/usr/lib/agentstrap
/usr/bin/agentstrap
/usr/share/applications/agentstrap.desktop
/usr/share/icons/hicolor/256x256/apps/agentstrap-linux.png
