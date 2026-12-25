import { useId, type ReactNode } from "react";
import { OverlayTrigger, Tooltip as BootstrapTooltip } from "react-bootstrap";

type TooltipProps = {
  text: string;
  children: ReactNode;
  placement?: "top" | "bottom" | "left" | "right";
  className?: string;
};

const Tooltip = ({ text, children, placement = "top", className = "" }: TooltipProps) => {
  const tooltipId = useId();

  return <OverlayTrigger
    placement={placement}
    popperConfig={{ strategy: "fixed" }}
    overlay={<BootstrapTooltip id={tooltipId}>{text}</BootstrapTooltip>}
  >
    <span className={className} aria-describedby={tooltipId}>{children}</span>
  </OverlayTrigger>;
};

export default Tooltip;
