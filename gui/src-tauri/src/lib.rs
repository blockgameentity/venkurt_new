use tauri::command;
use std::fs;
use std::path::Path;
use std::process::Command;

#[command]
fn read_directory(path: String) -> Result<Vec<String>, String> {
    let path = Path::new(&path);
    if !path.is_dir() {
        return Err(path.display().to_string());
    }

    match fs::read_dir(path) {
        Ok(entries) => {
            let mut file_names = Vec::new();
            for entry in entries {
                match entry {
                    Ok(entry) => {
                        file_names.push(entry.file_name().into_string().unwrap_or_else(|_| "Invalid filename".to_string()));
                    }
                    Err(_) => continue, // Handle error if necessary
                }
            }
            Ok(file_names)
        }
        Err(_) => Err("Failed to read directory".to_string()),
    }
}

#[command]
fn install_btn_on_click() {
    Command::new("./venkurt")
            .current_dir("./backend")
            .output()
            .expect("Failed to execute command");
}

#[cfg_attr(mobile, tauri::mobile_entry_point)]
pub fn run() {
    tauri::Builder::default()
        .plugin(tauri_plugin_fs::init())
        .plugin(tauri_plugin_opener::init())
        .invoke_handler(tauri::generate_handler![read_directory, install_btn_on_click])
        .run(tauri::generate_context!())
        .expect("error while running tauri application");
}
