class AgentstrapLinux < Formula
  desc "Roblox experience library and launcher for Linux"
  homepage "https://github.com/Agent-Technologies/Agentstrap"
  url "https://github.com/Agent-Technologies/Agentstrap/releases/download/V0.1.0/agentstrap-linux-x86_64.tar.gz"
  sha256 "288acb02ad951511418352faae4a4bee62f8e77c695642bffe54e7a5c5023dbe"
  version "0.1.0"
  license "MIT"

  def install
    bin.install "Agentstrap" => "agentstrap"
    (share/"agentstrap").install "LICENSE"
    (share/"icons/hicolor/256x256/apps").install "agentstrap.png" => "agentstrap-linux.png"
    (share/"applications").install "agentstrap.desktop"
  end

  def caveats
    "Run `agentstrap` to open the Linux Pre-Alpha. This formula does not launch desktop apps during installation."
  end

  test do
    assert_predicate bin/"agentstrap", :executable?
  end
end
