import { Col, Container, Row } from "react-bootstrap";

import PageBreadcrumb from "@/components/PageBreadcrumb";
import PurchasesCard from "./components/PurchasesCard";

const Index = () => {
  return (
    <Container fluid>
      <PageBreadcrumb title="Compras" />

      <Row className="justify-content-center">
        <Col xxl={12}>
          <PurchasesCard />
        </Col>
      </Row>
    </Container>
  );
};

export default Index;
