import yaml
import os
from jinja2 import Template


        
def generate_file_v1(data: dict, path: str, folder: str):
    if "variants" not in data:
        print(f"⚠ Skipping {path}, no variants defined.")
        return
    if "template" not in data:
        print(f"⚠ Skipping {path}, no template defined.")
        return
    template = Template(data["template"])
    config = data.get("config", {})
    for variant_name, variant in data["variants"].items():
        # Merge config into variant
        for key, value in config.items():
            if key not in variant:
                variant[key] = value
        variant["variant"] = variant_name
        variant["variants"] = data["variants"].keys()
        code = template.render(variant)
        out_path = os.path.join(folder, f"{variant_name}.cs")
        with open(out_path, "w", encoding="utf-8") as out:
            out.write(code)

        print(f"✔ Generated {out_path}")
    

def generate_files(folder: str):
    for file in os.scandir(folder):
        if file.is_dir():
            generate_files(file.path)
            continue
        if not (file.name.endswith(".yaml") or file.name.endswith(".yml")):
            continue

        path = file.path
        with open(path, "r", encoding="utf-8") as f:
            data = yaml.safe_load(f)
        if data is None:
            print(f"⚠ Skipping {path}, empty file.")
            continue
        version = data.get("version", "1.0.0")
        if version == "1.0.0":
            generate_file_v1(data, path, folder)
        else:
            print(f"⚠ Skipping {path}, unsupported version {version}.")
        

if __name__ == "__main__":
    import sys

    if len(sys.argv) != 2:
        print("Usage: python sharp_codegen.py <folder>")
        exit(1)

    generate_files(sys.argv[1])
