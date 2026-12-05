"""Run through qrenderdoc --python, using VerifyDescriptorCache.ps1."""
import collections
import glob
import json
import os
import subprocess
import time
import traceback

import renderdoc as rd


def actions_with_draws(actions):
    result = []
    for action in actions:
        if action.numIndices and action.numInstances:
            result.append(action)
        result.extend(actions_with_draws(action.children))
    return result


def main():
    root = os.environ["BIFROST_DESCRIPTOR_TEST_ROOT"]
    output = os.environ["BIFROST_DESCRIPTOR_TEST_OUTPUT"]
    gpu = os.environ["BIFROST_DESCRIPTOR_TEST_GPU"]
    os.environ["VK_LOADER_LAYERS_DISABLE"] = "~implicit~"
    os.environ["VK_LOADER_LAYERS_ALLOW"] = "*RENDERDOC*"
    os.environ["DISABLE_RTSS_LAYER"] = "1"
    exe = os.path.join(root, "artifacts/BifrostForgeCube.CSharp/Release/net8.0/BifrostForgeCube.CSharp.exe")
    args = subprocess.list2cmdline(["--smoke-test", "--gpu", gpu, "--present-mode", "Immediate"])
    result = rd.ExecuteAndInject(exe, "", args, [], os.path.join(output, "texture"), rd.CaptureOptions(), False)
    if result.result != rd.ResultCode.Succeeded:
        raise RuntimeError(str(result.result))
    control = rd.CreateTargetControl("", result.ident, "Forge descriptor regression", True)
    if control is None:
        raise RuntimeError("Could not connect to the captured process.")
    try:
        # Smoke switches the first draw to green at rendered frame 40. Capture
        # neighbouring presents as well, including the same slot's later reuse.
        control.QueueCapture(38, 10)
        deadline = time.monotonic() + 55
        received = 0
        while control.Connected() and time.monotonic() < deadline:
            message = control.ReceiveMessage(None)
            if message.type == rd.TargetControlMessageType.NewCapture:
                received += 1
                if received == 10:
                    break
    finally:
        control.Shutdown()
    captures = sorted(glob.glob(os.path.join(output, "texture_frame*.rdc")))
    if len(captures) != 10:
        raise RuntimeError("Expected 10 captures, got {}.".format(len(captures)))
    results = []
    for path in captures:
        capture = rd.OpenCaptureFile()
        controller = None
        try:
            status = capture.OpenFile(path, "", None)
            if status != rd.ResultCode.Succeeded:
                raise RuntimeError(str(status))
            status, controller = capture.OpenCapture(rd.ReplayOptions(), None)
            if status != rd.ResultCode.Succeeded:
                raise RuntimeError(str(status))
            draws = actions_with_draws(controller.GetRootActions())
            if len(draws) != 1:
                raise RuntimeError("Expected one indexed draw in {}.".format(path))
            calls = collections.Counter(str(chunk.name) for chunk in controller.GetStructuredFile().chunks)
            controller.SetFrameEvent(draws[-1].eventId, True)
            save = rd.TextureSave()
            save.resourceId = controller.GetPipelineState().GetOutputTargets()[0].resource
            save.destType = rd.FileType.PNG
            image = os.path.splitext(path)[0] + ".png"
            status = controller.SaveTexture(save, image)
            if status != rd.ResultCode.Succeeded:
                raise RuntimeError(str(status))
            results.append(dict(capture=path, image=image, descriptorUpdates=calls["vkUpdateDescriptorSets"], draws=len(draws)))
        finally:
            if controller is not None:
                controller.Shutdown()
            capture.Shutdown()
    return results


output = os.environ["BIFROST_DESCRIPTOR_TEST_OUTPUT"]
try:
    result = dict(frames=main())
    code = 0
except Exception:
    result = dict(error=traceback.format_exc())
    code = 1
with open(os.path.join(output, "replay.json"), "w") as file:
    json.dump(result, file, indent=2)
os._exit(code)
