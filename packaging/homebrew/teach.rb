# Teach Language - Homebrew Formula
# Formula for installing Teach programming language on macOS and Linux

class Teach < Formula
  desc "Simple programming language designed for educational purposes"
  homepage "https://github.com/githubnext/dsyme-swarm2"
  version "1.0.0"
  
  # These URLs would need to be updated when releases are available
  if OS.mac?
    if Hardware::CPU.intel?
      url "https://github.com/githubnext/dsyme-swarm2/releases/download/v1.0.0/Teach-1.0.0-macos-x64.tar.gz"
      sha256 "ece0ed4b934cf029576779d4e031ea4eb54ba79bd6a01417e134053d219ffd76"
    else
      url "https://github.com/githubnext/dsyme-swarm2/releases/download/v1.0.0/Teach-1.0.0-macos-arm64.tar.gz"
      sha256 "c89061634479b98f2f01f6e2acf98b86649d231504ffec4a674301d032664fc7"
    end
  elsif OS.linux?
    url "https://github.com/githubnext/dsyme-swarm2/releases/download/v1.0.0/Teach-1.0.0-linux-x64.tar.gz"
    sha256 "38b9a0bcc506e689204a82e0cd1833b533d3207cbbe9712118d4e5957ef0b76c"
  end
  
  license "MIT" # Update with actual license
  
  depends_on "dotnet" => :build
  
  def install
    # Install the binary
    bin.install "Teach" => "teach"
    
    # Install documentation
    doc.install "README.md"
    doc.install "SPECIFICATION.md"
    doc.install "BUILD.md"
    
    # Install examples
    share.install "examples"
    
    # Make sure the binary is executable
    chmod 0755, bin/"teach"
  end
  
  def caveats
    <<~EOS
      Teach has been installed successfully!
      
      To get started:
        1. Run an example: teach #{share}/examples/hello.teach
        2. Start interactive mode: teach --interactive
        3. View help: teach --help
      
      Documentation is available at:
        #{doc}
      
      Example programs are available at:
        #{share}/examples
    EOS
  end
  
  test do
    # Test that the binary exists and runs
    assert_match "Teach", shell_output("#{bin}/teach --help")
    
    # Test running an example program
    (testpath/"test.teach").write <<~EOS
      function main() {
          print("Hello, Homebrew!");
      }
      main();
    EOS
    
    output = shell_output("#{bin}/teach #{testpath}/test.teach")
    assert_match "Hello, Homebrew!", output
  end
end