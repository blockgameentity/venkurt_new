package main

import (
	"io"
	"log"
	"os"
	"os/exec"
	"path/filepath"
)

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
	srcInfo, err := os.Stat(src)
	if err != nil {
		return err
	}

	if !srcInfo.IsDir() {
		return &os.PathError{Op: "copy", Path: src, Err: err}
	}

	err = os.MkdirAll(dst, srcInfo.Mode())
	if err != nil {
		return err
	}

	return filepath.Walk(src, func(path string, info os.FileInfo, err error) error {
		if err != nil {
			return err
		}

		relPath, err := filepath.Rel(src, path)
		if err != nil {
			return err
		}
		dstPath := filepath.Join(dst, relPath)

		if info.IsDir() {
			return os.MkdirAll(dstPath, info.Mode())
		}

		return copyFile(path, dstPath)
	})
}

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
	
	srcInfo, err := os.Stat(src)
	if err != nil {
		return err
	}
	return os.Chmod(dst, srcInfo.Mode())
}