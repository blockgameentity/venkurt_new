package main

import (
	"log"
	"io"
	"os"
	"os/exec"
	"sync"
	"path/filepath"

	"github.com/schollz/progressbar/v3"
)

func buildTauri(wg *sync.WaitGroup, bar *progressbar.ProgressBar) {
	defer wg.Done()
	defer bar.Add(1)

	log.Println("Building Tauri...")
	cmd := exec.Command("bun", "run", "tauri", "build")
	cmd.Dir = "gui"
	cmd.Stdout = os.Stdout
	cmd.Stderr = os.Stderr

	err := cmd.Run()
	if err != nil {
		log.Fatalf("Failed to execute 'bun run tauri build': %v", err)
	}

	log.Println("Tauri build completed.")
}

func buildBackend(wg *sync.WaitGroup, bar *progressbar.ProgressBar) {
	defer wg.Done()
	defer bar.Add(1)

	log.Println("Building Backend...")
	cmd := exec.Command("dotnet", "publish", "-r", "win-x64", "-c", "Release")
	cmd.Dir = "repo/venkurt"
	cmd.Stdout = os.Stdout
	cmd.Stderr = os.Stderr

	err := cmd.Run()
	if err != nil {
		log.Fatalf("Failed to execute 'dotnet publish -r win-x64 -c Release': %v", err)
	}

	log.Println("Backend build completed.")
}

func buildModules(wg *sync.WaitGroup, bar *progressbar.ProgressBar) {
	defer wg.Done()
	defer bar.Add(1)

	log.Println("Building Modules...")
	compileCsFilesInModules()
	log.Println("Modules build completed.")
}

func checkAndInstallTool(toolName string) {
	cmd := exec.Command(toolName, "--version")
	if toolName == "dotnet-sdk" {
		cmd = exec.Command("dotnet", "--version")	
	}
	err := cmd.Run()

	if err != nil {
		log.Printf("'%s' is not installed. Installing using Scoop...\n", toolName)
		cmd = exec.Command("scoop", "install", toolName)
		err = cmd.Run()
		if err != nil {
			log.Fatalf("Failed to install '%s' using Scoop: %v", toolName, err)
		}
		log.Printf("'%s' has been successfully installed!\n", toolName)
	} else {
		log.Printf("'%s' is already installed.\n", toolName)
	}
}

func installRequirements() {
	requirements := []string{"bun", "dotnet-sdk"}

	for _, value := range requirements {
		checkAndInstallTool(value)
	}
}

func CopyFolder(src, dst string) error {
	// Get properties of the source folder
	srcInfo, err := os.Stat(src)
	if err != nil {
		return err
	}

	if !srcInfo.IsDir() {
		return &os.PathError{Op: "copy", Path: src, Err: err}
	}

	// Create the destination folder
	err = os.MkdirAll(dst, srcInfo.Mode())
	if err != nil {
		return err
	}

	// Walk through the source directory
	return filepath.Walk(src, func(path string, info os.FileInfo, err error) error {
		if err != nil {
			return err
		}

		// Create the corresponding destination path
		relPath, err := filepath.Rel(src, path)
		if err != nil {
			return err
		}
		dstPath := filepath.Join(dst, relPath)

		// If it's a directory, create it
		if info.IsDir() {
			return os.MkdirAll(dstPath, info.Mode())
		}

		// If it's a file, copy it
		return copyFile(path, dstPath)
	})
}

// Helper function to copy a single file
func copyFile(src, dst string) error {
	sourceFile, err := os.Open(src)
	if err != nil {
		return err
	}
	defer sourceFile.Close()

	destFile, err := os.Create(dst)
	if err != nil {
		return err
	}
	defer destFile.Close()

	_, err = io.Copy(destFile, sourceFile)
	if err != nil {
		return err
	}

	// Copy file permissions
	srcInfo, err := os.Stat(src)
	if err != nil {
		return err
	}
	return os.Chmod(dst, srcInfo.Mode())
}

func main() {
	os.RemoveAll(AbsolutePath + "/repo/venkurt/Modules/bin/")
	os.RemoveAll(AbsolutePath + "/repo/venkurt/Modules/obj/")
	
	installRequirements()

	var wg sync.WaitGroup

	bar := progressbar.NewOptions(3,
		progressbar.OptionSetDescription("Building..."),
		progressbar.OptionSetTheme(progressbar.Theme{
			Saucer:        "#",
			SaucerPadding: " ",
			BarStart:      "[",
			BarEnd:        "]",
		}),
		progressbar.OptionClearOnFinish(),
	)

	wg.Add(2)

	go buildTauri(&wg, bar)
	go buildBackend(&wg, bar)

	wg.Wait()

	wg.Add(1)
	go buildModules(&wg, bar)

	wg.Wait()

	os.Mkdir("dist", os.ModePerm)
	copyFile(AbsolutePath + "/gui/src-tauri/target/release/gui.exe", AbsolutePath + "/dist/venkurt.exe")
	CopyFolder(AbsolutePath + "/repo/venkurt/bin/Release/net9.0/win-x64/publish", AbsolutePath + "/dist/backend")
	copyFile(AbsolutePath + "/dist/backend/git2-3f4182d.dll", AbsolutePath + "/dist/backend/git2-a418d9d.dll")
	CopyFolder(AbsolutePath + "/repo/venkurt/Modules/bin/Release/net9.0", AbsolutePath + "/dist/backend/modules")
	os.Remove(AbsolutePath + "/dist/backend/modules/venkurt.dll")

	log.Println("Build completed successfully!")
}