package main

import (
	"log"
	"os"
	"os/exec"
	"sync"
	"github.com/schollz/progressbar/v3"
)

func buildFrontend(wg *sync.WaitGroup, bar *progressbar.ProgressBar) {
	defer wg.Done()
	defer bar.Add(1)

	log.Println("Building frontend...")
	cmd := exec.Command("dotnet", "publish", "-r", "win-x64", "-c", "Release")
	cmd.Dir = "gui/gui"
	cmd.Stdout = os.Stdout
	cmd.Stderr = os.Stderr

	err := cmd.Run()
	if err != nil {
		log.Fatalf("Failed to execute build command for frontend: %v", err)
	}

	log.Println("Frontend build completed.")
}

func buildBackend(wg *sync.WaitGroup, bar *progressbar.ProgressBar) {
	defer wg.Done()
	defer bar.Add(1)

	log.Println("Building backend...")
	cmd := exec.Command("dotnet", "publish", "-r", "win-x64", "-c", "Release")
	cmd.Dir = "repo/venkurt"
	cmd.Stdout = os.Stdout
	cmd.Stderr = os.Stderr

	err := cmd.Run()
	if err != nil {
		log.Fatalf("Failed to execute build command for backend: %v", err)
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

	go buildFrontend(&wg, bar)
	go buildBackend(&wg, bar)

	wg.Wait()

	wg.Add(1)
	go buildModules(&wg, bar)

	wg.Wait()

	os.Mkdir("dist", os.ModePerm)
	CopyFolder(AbsolutePath + "/gui/gui/bin/Release/net9.0/win-x64/publish", AbsolutePath + "/dist")
	CopyFolder(AbsolutePath + "/repo/venkurt/bin/Release/net9.0/win-x64/publish", AbsolutePath + "/dist/backend")
	copyFile(AbsolutePath + "/dist/backend/git2-3f4182d.dll", AbsolutePath + "/dist/backend/git2-a418d9d.dll")
	CopyFolder(AbsolutePath + "/repo/venkurt/Modules/bin/Release/net9.0", AbsolutePath + "/dist/backend/modules")
	os.Remove(AbsolutePath + "/dist/backend/modules/venkurt.dll")

	log.Println("Build completed successfully!")
}