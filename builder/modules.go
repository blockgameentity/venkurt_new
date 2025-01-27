package main

import (
	"fmt"
	"log"
	"os"
	"os/exec"
	"path/filepath"
	"strings"
)

type CsprojTemplateData struct {
	Name        string
	Description string
	BackendDllPath string
	LibGit2SharpDllPath string
}

func compileCsFilesInModules() {
	modulesDir := "repo/venkurt/Modules/"
	templateFile := "builder/template.csproj"
	backendDllPath := AbsolutePath + "/repo/venkurt/bin/Release/net9.0/win-x64/publish/venkurt.dll"
	libGit2SharpDllPath := AbsolutePath + "/libgit2sharp/repo/artifacts/bin/LibGit2Sharp/release/LibGit2Sharp.dll"

	files, err := os.ReadDir(modulesDir)
	if err != nil {
		log.Fatalf("Failed to read directory '%s': %v", modulesDir, err)
	}
	
	for _, file := range files {
		if strings.HasSuffix(file.Name(), ".cs") {
			csprojFilePath := filepath.Join(modulesDir, file.Name()+".csproj")

			csprojData := CsprojTemplateData{
				Name:        strings.TrimSuffix(file.Name(), ".cs"),
				Description: fmt.Sprintf("Generated assembly for %s", file.Name()),
				BackendDllPath: backendDllPath,
				LibGit2SharpDllPath: libGit2SharpDllPath,
			}

			if err := copyAndEditCsprojTemplate(templateFile, csprojFilePath, csprojData); err != nil {
				log.Printf("Failed to create .csproj for '%s': %v", file.Name(), err)
				continue
			}

			if err := compileCsproj(csprojFilePath); err != nil {
				log.Printf("Failed to compile '%s': %v", file.Name(), err)
			}

			if err := os.Remove(csprojFilePath); err != nil {
				log.Printf("Failed to delete .csproj file '%s': %v", csprojFilePath, err)
			} else {
				log.Printf("Deleted .csproj file: %s", csprojFilePath)
			}
		}
	}
}

func copyAndEditCsprojTemplate(templateFile, csprojFilePath string, data CsprojTemplateData) error {
	templateContent, err := os.ReadFile(templateFile)
	if err != nil {
		return fmt.Errorf("failed to read template file '%s': %v", templateFile, err)
	}

	csprojFile, err := os.Create(csprojFilePath)
	if err != nil {
		return fmt.Errorf("failed to create .csproj file '%s': %v", csprojFilePath, err)
	}
	defer csprojFile.Close()

	templateStr := string(templateContent)
	templateStr = strings.ReplaceAll(templateStr, "{{.Name}}", data.Name)
	templateStr = strings.ReplaceAll(templateStr, "{{.Description}}", data.Description)
	templateStr = strings.ReplaceAll(templateStr, "{{.BackendDllPath}}", data.BackendDllPath)
	templateStr = strings.ReplaceAll(templateStr, "{{.LibGit2SharpDllPath}}", data.LibGit2SharpDllPath)

	_, err = csprojFile.WriteString(templateStr)
	if err != nil {
		return fmt.Errorf("failed to write to .csproj file '%s': %v", csprojFilePath, err)
	}

	log.Printf("Created .csproj file: %s", csprojFilePath)
	return nil
}

func compileCsproj(csprojFilePath string) error {
	cmd := exec.Command("dotnet", "build", csprojFilePath, "/p:Configuration=Release")
	cmd.Stdout = os.Stdout
	cmd.Stderr = os.Stderr

	err := cmd.Run()
	if err != nil {
		return fmt.Errorf("dotnet build failed for '%s': %v", csprojFilePath, err)
	}

	log.Printf("Successfully compiled '%s'", csprojFilePath)
	return nil
}